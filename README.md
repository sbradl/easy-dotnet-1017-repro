# Repro for easy-dotnet.nvim #1017

Generated solution: 181 projects (115 libraries, 10 runnable apps, 56 MSTest projects), `net10.0`.

1. `dotnet build Repro.sln`
2. Open Neovim in this folder, run `:Dotnet run`, select `Repro.sln` if asked.
3. Select `App001` and let it finish.
4. Type `:Dotnet run` again (the picker does not reopen by itself): nothing is visible for about 2 s, then the picker opens.
5. Cancel the picker and run `:Dotnet run` again: the picker is fast.

Measured on Linux, Neovim 0.13.0, easydotnet 3.4.48, plugin commit a62b297, LSP disabled:

| Previous action | Time until picker opens |
|---|---|
| Project selected | 1.92 s, 1.94 s, 1.89 s |
| Picker cancelled | 0.02 s |

In my real solution on Windows (also 181 projects) the slow case takes about 10 s.
