using System.IO;
using Tamp;
using Xunit;

namespace Tamp.Vite.V5.Tests;

public sealed class ViteTests
{
    private static Tool FakeTool(string name = "vite") =>
        new(AbsolutePath.Create(Path.Combine(Path.GetTempPath(), name)));

    private static int IndexOf(IReadOnlyList<string> args, string value, int start = 0)
    {
        for (var i = start; i < args.Count; i++)
            if (args[i] == value) return i;
        return -1;
    }

    [Fact]
    public void Every_Verb_Uses_Tool_Path()
    {
        var t = FakeTool();
        Assert.Equal(t.Executable.Value, Vite.Dev(t).Executable);
        Assert.Equal(t.Executable.Value, Vite.BuildProject(t).Executable);
        Assert.Equal(t.Executable.Value, Vite.Preview(t).Executable);
        Assert.Equal(t.Executable.Value, Vite.OptimizeDeps(t).Executable);
        Assert.Equal(t.Executable.Value, Vite.Raw(t, "--version").Executable);
    }

    [Fact]
    public void Verbs_Begin_With_Their_Verb_Token()
    {
        Assert.Equal("dev", Vite.Dev(FakeTool()).Arguments[0]);
        Assert.Equal("build", Vite.BuildProject(FakeTool()).Arguments[0]);
        Assert.Equal("preview", Vite.Preview(FakeTool()).Arguments[0]);
        Assert.Equal("optimize", Vite.OptimizeDeps(FakeTool()).Arguments[0]);
    }

    [Fact]
    public void Common_Flags_Round_Trip_On_Dev()
    {
        var plan = Vite.Dev(FakeTool(), s => s
            .SetConfig("vite.config.ts")
            .SetMode("staging")
            .SetBase("/app/")
            .SetLogLevel("warn")
            .SetClearScreen(false)
            .SetForce()
            .SetDebug("resolve")
            .SetFilter("plugin:*"));
        var args = plan.Arguments;
        Assert.Contains("--config", args);
        Assert.Contains("vite.config.ts", args);
        Assert.Contains("--mode", args);
        Assert.Contains("staging", args);
        Assert.Contains("--base", args);
        Assert.Contains("/app/", args);
        Assert.Contains("--logLevel", args);
        Assert.Contains("warn", args);
        Assert.Contains("--no-clearScreen", args);
        Assert.Contains("--force", args);
        Assert.Contains("--debug", args);
        Assert.Contains("resolve", args);
        Assert.Contains("--filter", args);
        Assert.Contains("plugin:*", args);
    }

    [Fact]
    public void Dev_Host_Without_Value_Just_Emits_Flag()
    {
        var plan = Vite.Dev(FakeTool(), s => s.SetHost(""));
        var args = plan.Arguments;
        var hostIdx = IndexOf(args, "--host");
        Assert.True(hostIdx >= 0);
        // The arg after --host is either nothing (last) or something other than a value.
        Assert.True(hostIdx == args.Count - 1 || args[hostIdx + 1].StartsWith("--"));
    }

    [Fact]
    public void Dev_Host_With_Value_Emits_Value_After_Flag()
    {
        var plan = Vite.Dev(FakeTool(), s => s.SetHost("0.0.0.0"));
        var args = plan.Arguments;
        var hostIdx = IndexOf(args, "--host");
        Assert.Equal("0.0.0.0", args[hostIdx + 1]);
    }

    [Fact]
    public void Dev_Port_And_StrictPort_Round_Trip()
    {
        var plan = Vite.Dev(FakeTool(), s => s.SetPort(5174).SetStrictPort());
        Assert.Equal(["dev", "--port", "5174", "--strictPort"], plan.Arguments);
    }

    // Vite 5 removed --https; the CLI answers "Unknown option `--https`" (#21).
    [Fact]
    public void Https_Throws_And_Names_The_Replacement()
    {
#pragma warning disable CS0618 // Testing the obsolete members.
        var dev = Assert.Throws<InvalidOperationException>(() => Vite.Dev(FakeTool(), s => s.SetHttps()));
        var preview = Assert.Throws<InvalidOperationException>(() => Vite.Preview(FakeTool(), s => s.SetHttps()));
        Assert.Equal(["dev"], Vite.Dev(FakeTool(), s => s.SetHttps(false)).Arguments);
#pragma warning restore CS0618
        Assert.Contains("plugin-basic-ssl", dev.Message);
        Assert.Contains("plugin-basic-ssl", preview.Message);
    }

    // Only dev and optimize have --force; the others answer "Unknown option `--force`" (#21).
    [Fact]
    public void Force_Is_Emitted_Only_Where_Vite_Accepts_It()
    {
        Assert.Equal(["dev", "--force"], Vite.Dev(FakeTool(), s => s.SetForce()).Arguments);
        Assert.Equal(["optimize", "--force"], Vite.OptimizeDeps(FakeTool(), s => s.SetForce()).Arguments);
        Assert.Equal(["build"], Vite.BuildProject(FakeTool(), s => s.SetForce()).Arguments);
        Assert.Equal(["preview"], Vite.Preview(FakeTool(), s => s.SetForce()).Arguments);
    }

    [Fact]
    public void Dev_Root_Sits_Last()
    {
        var plan = Vite.Dev(FakeTool(), s => s.SetPort(3000).SetRoot("./frontend"));
        Assert.Equal("./frontend", plan.Arguments[^1]);
    }

    [Fact]
    public void Build_Default_Is_Just_The_Verb()
    {
        var plan = Vite.BuildProject(FakeTool());
        Assert.Equal(["build"], plan.Arguments);
    }

    [Fact]
    public void Build_All_Flags_Round_Trip()
    {
        var plan = Vite.BuildProject(FakeTool(), s => s
            .SetOutDir("dist")
            .SetAssetsDir("static")
            .SetAssetsInlineLimit(4096)
            .SetSsr("src/entry-server.ts")
            .SetSourcemap("hidden")
            .SetMinify("terser")
            .SetManifest()
            .SetSsrManifest()
            .SetEmptyOutDir(true)
            .SetWatch()
            .AddTarget("es2020"));
        Assert.Equal(
            [
                "build",
                "--outDir", "dist",
                "--assetsDir", "static",
                "--assetsInlineLimit", "4096",
                "--ssr", "src/entry-server.ts",
                "--sourcemap", "hidden",
                "--minify", "terser",
                "--manifest",
                "--ssrManifest",
                "--emptyOutDir",
                "--watch",
                "--target", "es2020",
            ],
            plan.Arguments);
    }

    // Vite keeps only the last --target, and has no list form on the command line (#21).
    [Fact]
    public void Build_Two_Different_Targets_Throw_Instead_Of_Building_For_The_Last()
    {
        var ex = Assert.Throws<InvalidOperationException>(
            () => Vite.BuildProject(FakeTool(), s => s.AddTarget("es2020").AddTarget("safari14")));
        Assert.Contains("es2020, safari14", ex.Message);
        Assert.Contains("build.target", ex.Message);
    }

    [Fact]
    public void Build_The_Same_Target_Twice_Is_Emitted_Once()
    {
        var plan = Vite.BuildProject(FakeTool(), s => s.AddTarget("es2020").AddTarget("es2020"));
        Assert.Equal(["build", "--target", "es2020"], plan.Arguments);
    }

    [Fact]
    public void Build_EmptyOutDir_False_Uses_Equals_Form()
    {
        var plan = Vite.BuildProject(FakeTool(), s => s.SetEmptyOutDir(false));
        Assert.Contains("--emptyOutDir=false", plan.Arguments);
        Assert.DoesNotContain("--emptyOutDir", plan.Arguments.Where(a => a == "--emptyOutDir"));
    }

    [Fact]
    public void Build_Ssr_Without_Entry_Just_Emits_Flag()
    {
        var plan = Vite.BuildProject(FakeTool(), s => s.SetSsr());
        var args = plan.Arguments;
        var idx = IndexOf(args, "--ssr");
        Assert.True(idx >= 0);
        Assert.True(idx == args.Count - 1 || args[idx + 1].StartsWith("--"));
    }

    [Fact]
    public void Preview_Common_Flags_Round_Trip()
    {
        var plan = Vite.Preview(FakeTool(), s => s
            .SetHost("0.0.0.0")
            .SetPort(4173)
            .SetStrictPort()
            .SetOpen("/")
            .SetOutDir("dist"));
        Assert.Equal(
            ["preview", "--host", "0.0.0.0", "--port", "4173", "--strictPort", "--open", "/", "--outDir", "dist"],
            plan.Arguments);
    }

    [Fact]
    public void OptimizeDeps_With_Force()
    {
        var plan = Vite.OptimizeDeps(FakeTool(), s => s.SetForce());
        Assert.Equal("optimize", plan.Arguments[0]);
        Assert.Contains("--force", plan.Arguments);
    }

    [Fact]
    public void Raw_Requires_At_Least_One_Arg()
    {
        Assert.Throws<ArgumentException>(() => Vite.Raw(FakeTool()));
    }

    [Fact]
    public void Raw_Forwards_Arguments_Verbatim()
    {
        var plan = Vite.Raw(FakeTool(), "--config", "vite.config.ts");
        Assert.Equal(["--config", "vite.config.ts"], plan.Arguments);
    }

    [Fact]
    public void Null_Tool_Throws_For_Every_Verb()
    {
        Assert.Throws<ArgumentNullException>(() => Vite.Dev(null!));
        Assert.Throws<ArgumentNullException>(() => Vite.BuildProject(null!));
        Assert.Throws<ArgumentNullException>(() => Vite.Preview(null!));
        Assert.Throws<ArgumentNullException>(() => Vite.OptimizeDeps(null!));
        Assert.Throws<ArgumentNullException>(() => Vite.Raw(null!, "--help"));
    }

    [Fact]
    public void Working_Directory_And_Env_Flow_To_Plan()
    {
        var cwd = Path.GetTempPath();
        var plan = Vite.BuildProject(FakeTool(), s => s
            .SetWorkingDirectory(cwd)
            .SetEnv("VITE_API_URL", "https://api.example.com"));
        Assert.Equal(cwd, plan.WorkingDirectory);
        Assert.Equal("https://api.example.com", plan.Environment["VITE_API_URL"]);
    }
}
