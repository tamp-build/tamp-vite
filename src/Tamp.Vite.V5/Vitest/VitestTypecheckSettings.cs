namespace Tamp.Vite.V5;

/// <summary>
/// Settings for a single Vitest run with type checking: <c>vitest run --typecheck</c>, or
/// <c>vitest run --typecheck.only</c> with <see cref="Only"/>.
/// </summary>
/// <remarks>
/// <para>Vitest 1.0 removed the <c>vitest typecheck</c> command in favour of these flags. By default, type tests
/// are the <c>*.test-d.ts</c> files.</para>
/// <para>Vitest 1.x starts <c>tsc</c> from <c>PATH</c>. A project-local TypeScript is only found when
/// <c>node_modules/.bin</c> is on it; without that the run ends with "Typecheck Error".</para>
/// </remarks>
public sealed class VitestTypecheckSettings : VitestSettingsBase
{
    /// <summary>
    /// Run only the type tests. Maps to <c>--typecheck.only</c>. When false, the regular tests run as well
    /// (<c>--typecheck</c>).
    /// </summary>
    public bool Only { get; set; }

    public VitestTypecheckSettings SetOnly(bool v = true) { Only = v; return this; }

    protected override IEnumerable<string> BuildVerbArguments()
    {
        var args = new List<string> { "run" };
        EmitCommonArguments(args);
        args.Add(Only ? "--typecheck.only" : "--typecheck");
        return args;
    }
}
