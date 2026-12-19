export async function load({sources}) {
    const {loadPyodide} = await import('/pyodide.mjs');
    const py = await loadPyodide({indexURL:location.href});
    for (const [name, text] of Object.entries(sources)) {
        if (name === 'entry') continue;
        const path = '/bench/' + name;
        py.FS.mkdirTree(path.slice(0, path.lastIndexOf('/')));
        py.FS.writeFile(path, text);
    }
    py.runPython(sources.entry);
    const measure = py.globals.get('measure');
    const version = 'CPython ' + py.runPython('sys.version.split()[0]') + ' · Pyodide ' + py.version;
    return {measure, version};
}
