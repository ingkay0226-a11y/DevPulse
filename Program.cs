using Spectre.Console;

// Header
AnsiConsole.Write(
    new FigletText("DevPulse")
        .Color(Color.Cyan1)
        .Centered());

AnsiConsole.MarkupLine("[grey]A developer productivity dashboard built with Spectre.Console[/]");
AnsiConsole.WriteLine();

// System Info Panel
var systemPanel = new Panel(
    new Markup(
        $"[bold]OS:[/] {Environment.OSVersion}\n" +
        $"[bold]Machine:[/] {Environment.MachineName}\n" +
        $"[bold].NET:[/] {Environment.Version}\n" +
        $"[bold]CPUs:[/] {Environment.ProcessorCount}"))
    .Header("[cyan]System Info[/]")
    .Border(BoxBorder.Rounded)
    .BorderColor(Color.Cyan1);

AnsiConsole.Write(systemPanel);
AnsiConsole.WriteLine();

// Project Status Table
var table = new Table()
    .Border(TableBorder.Rounded)
    .BorderColor(Color.Grey)
    .Title("[yellow bold]Project Status[/]");

table.AddColumn(new TableColumn("[bold]Project[/]").Centered());
table.AddColumn(new TableColumn("[bold]Branch[/]").Centered());
table.AddColumn(new TableColumn("[bold]Build[/]").Centered());
table.AddColumn(new TableColumn("[bold]Tests[/]").Centered());
table.AddColumn(new TableColumn("[bold]Coverage[/]").Centered());

table.AddRow("api-gateway", "main", "[green]Pass[/]", "[green]142/142[/]", "[green]94%[/]");
table.AddRow("auth-service", "main", "[green]Pass[/]", "[green]89/89[/]", "[green]87%[/]");
table.AddRow("user-service", "feature/oauth", "[yellow]Building[/]", "[yellow]Running...[/]", "[grey]--[/]");
table.AddRow("notification-svc", "main", "[red]Failed[/]", "[red]71/78[/]", "[red]62%[/]");
table.AddRow("payment-engine", "hotfix/retry", "[green]Pass[/]", "[green]203/203[/]", "[green]91%[/]");

AnsiConsole.Write(table);
AnsiConsole.WriteLine();

// Recent Activity Tree
var tree = new Tree("[yellow bold]Recent Activity[/]")
    .Guide(TreeGuide.BoldLine);

var deployNode = tree.AddNode("[green]Deployments[/]");
deployNode.AddNode("[grey]2 min ago[/]  api-gateway → [green]prod[/]");
deployNode.AddNode("[grey]15 min ago[/] auth-service → [cyan]staging[/]");
deployNode.AddNode("[grey]1 hr ago[/]   payment-engine → [green]prod[/]");

var alertNode = tree.AddNode("[red]Alerts[/]");
alertNode.AddNode("[red]notification-svc: 7 test failures on main[/]");
alertNode.AddNode("[yellow]user-service: build queued (3rd in line)[/]");

var prNode = tree.AddNode("[cyan]Pull Requests[/]");
prNode.AddNode("[green]#412[/] Add OAuth2 PKCE flow [grey](+340 -28)[/]");
prNode.AddNode("[green]#409[/] Fix payment retry logic [grey](+52 -11)[/]");
prNode.AddNode("[yellow]#405[/] Migrate to structured logging [grey](+891 -432)[/]");

AnsiConsole.Write(tree);
AnsiConsole.WriteLine();

// Progress simulation
AnsiConsole.Status()
    .Spinner(Spinner.Known.Dots)
    .SpinnerStyle(Style.Parse("cyan"))
    .Start("[cyan]Refreshing metrics...[/]", ctx =>
    {
        Thread.Sleep(1500);
        ctx.Status("[cyan]Fetching deployment status...[/]");
        Thread.Sleep(1000);
        ctx.Status("[cyan]Checking CI pipelines...[/]");
        Thread.Sleep(1000);
    });

// Summary Rule
AnsiConsole.Write(new Rule("[green]Dashboard refreshed[/]").RuleStyle("grey"));
AnsiConsole.MarkupLine("[grey]Last updated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "[/]");
