// Browser-only bindings. The Z42 controller supplies ordered requests and
// independently checks every result. Each invocation owns a fresh Chromium.
import { chromium } from 'playwright-core';
import { readFile } from 'node:fs/promises';
import { extname } from 'node:path';

const [manifest, plan] = process.argv.slice(2);
const assets = JSON.parse(await readFile(manifest, "utf8"));
const files = new Map(Object.entries(assets.files));
const sources = {};
for (const [name, path] of Object.entries(assets.sources)) {
    sources[name] = await readFile(path, "utf8");
}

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
