// Browser-only bindings. The Z42 controller supplies ordered requests and
// independently checks every result. Each invocation owns a fresh Chromium.
import { chromium } from 'playwright-core';
import { readFile, readdir } from 'node:fs/promises';
import { extname, join } from 'node:path';

const [language, plan] = process.argv.slice(2);
const root = 'artifacts/bweb';
const files = new Map();
const sources = {};
if (language === 'z42-interp') {
    for (const name of await readdir(root + '/rt/libs')) {
        if (name.endsWith('.zpkg')) files.set(name, root + '/rt/libs/' + name);
    }
    files.set('candidate.zpkg', 'src/z42/artifacts/release/dist/candidate.zpkg');
    for (const name of ['z42.js', 'z42.wasm']) files.set(name, root + '/rt/pkg-web/' + name);
} else if (language === 'python') {
    const dir = 'src/browser/host/node_modules/pyodide';
    for (const name of await readdir(dir)) files.set(name, join(dir, name));
    for (const name of await readdir('src/python', {recursive: true})) {
        if (name === 'registry.py' || (name.startsWith('cases/') && name.endsWith('.py'))) {
            sources[name] = await readFile(join('src/python', name), 'utf8');
        }
    }
    sources.entry = await readFile('src/browser/python.py', 'utf8');
} else if (language === 'csharp') {
    const dir = root + '/dotnet/wwwroot/_framework';
    for (const name of await readdir(dir)) files.set(name, join(dir, name));
} else throw Error(language);

files.set('adapter.mjs', 'src/browser/host/' + language + '.mjs');
const browser = await chromium.launch({executablePath: process.env.CHROME_BIN || '/usr/bin/chromium'});
try {
    const page = await browser.newPage({serviceWorkers: 'block'});
    page.on('console', msg => { if (msg.type() === 'error') console.error(msg.text()); });
    const types = {'.js':'text/javascript', '.mjs':'text/javascript', '.wasm':'application/wasm', '.json':'application/json'};
    await page.route('**/*', route => {
        const url = new URL(route.request().url());
        if (url.origin !== 'https://bench.invalid') return route.abort();
        const name = url.pathname.slice(1);
        if (!name) return route.fulfill({contentType:'text/html', body:'<!doctype html><title>Bench</title>'});
        if (!files.has(name)) return route.fulfill({status:404});
        return route.fulfill({path:files.get(name), contentType:types[extname(name)] || 'application/octet-stream'});
    });
    await page.goto('https://bench.invalid/');
    const result = await page.evaluate(async ({sources, names, requests}) => {
        const {load} = await import('/adapter.mjs');
        const {measure, version} = await load({sources, names});
        return {version, rows:requests.map(r => JSON.parse(measure(r.case, JSON.stringify(r.input), r.loops, r.warmup)))};
    }, {sources, names:[...files.keys()], requests:JSON.parse(await readFile(plan, 'utf8'))});
    console.log(JSON.stringify({...result, browser:browser.version()}));
} finally {
    await browser.close();
}
