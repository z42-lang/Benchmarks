export async function load() {
    const {dotnet} = await import('/dotnet.js');
    const runtime = await dotnet.create();
    const app = await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName);
    const measure = app.Program.Measure;
    const version = app.Program.Version();
    return {measure, version};
}
