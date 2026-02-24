using Microsoft.VisualBasic;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.IO;
using System.Net;
using System.Numerics;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

Microsoft Windows[Version 10.0.19044.6937]
(c) Корпорация Майкрософт (Microsoft Corporation). Все права защищены.

C:\Users\tyabin_i>git
usage: git[-v | --version][-h | --help][-C<path>][-c < name >=< value >]
           [--exec - path[=< path >]][--html - path][--man - path][--info - path]
           [-p | --paginate | -P | --no - pager][--no - replace - objects][--no - lazy - fetch]
           [--no - optional - locks][--no - advice][--bare][--git - dir =< path >]
           [--work - tree =< path >][--namespace=<name>] [--config-env=<name>=<envvar>]
           <command> [<args>]

These are common Git commands used in various situations:

start a working area(see also: git help tutorial)
   clone Clone a repository into a new directory
   init       Create an empty Git repository or reinitialize an existing one

work on the current change(see also: git help everyday)
   add Add file contents to the index
   mv Move or rename a file, a directory, or a symlink
   restore    Restore working tree files
   rm Remove files from the working tree and from the index

examine the history and state(see also: git help revisions)
   bisect Use binary search to find the commit that introduced a bug
   diff Show changes between commits, commit and working tree, etc
   grep Print lines matching a pattern
   log Show commit logs
   show Show various types of objects
   status Show the working tree status

grow, mark and tweak your common history
   backfill Download missing objects in a partial clone
   branch     List, create, or delete branches
   commit     Record changes to the repository
   merge      Join two or more development histories together
   rebase     Reapply commits on top of another base tip
   reset      Set `HEAD` or the index to a known state
   switch     Switch branches
   tag Create, list, delete or verify tags

collaborate(see also: git help workflows)
   fetch Download objects and refs from another repository
   pull Fetch from and integrate with another repository or a local branch
   push Update remote refs along with associated objects

'git help -a' and 'git help -g' list available subcommands and some
concept guides.See 'git help <command>' or 'git help <concept>'
to read about a specific subcommand or concept.
See 'git help git' for an overview of the system.

C:\Users\tyabin_i>cd..

C:\Users>cd..

C:\>cd "Program Files"

C:\Program Files>mkdir "Learn"

C:\Program Files>cd Learn

C:\Program Files\Learn>cd..

C:\Program Files>cd..

C:\>cd Users

C:\Users>cd student
Отказано в доступе.

C:\Users>cd tyabin_i

C:\Users\tyabin_i>mkdir "Learn"

C:\Users\tyabin_i>cd Learn

C:\Users\tyabin_i\Learn>git init
Initialized empty Git repository in C:/Users/tyabin_i/Learn/.git/

C:\Users\tyabin_i\Learn>git status
On branch master

No commits yet

nothing to commit (create/copy files and use "git add" to track)

C:\Users\tyabin_i\Learn>echo "Создал файл" > NewFile.txt

C:\Users\tyabin_i\Learn>git status
On branch master

No commits yet

Untracked files:
  (use "git add <file>..." to include in what will be committed)
        NewFile.txt

nothing added to commit but untracked files present(use "git add" to track)

C:\Users\tyabin_i\Learn>git add NewFile.txt

C:\Users\tyabin_i\Learn>git status
On branch master

No commits yet

Changes to be committed:
  (use "git rm --cached <file>..." to unstage)
        new file:   NewFile.txt


C:\Users\tyabin_i\Learn>git commit
Aborting commit due to empty commit message.

C:\Users\tyabin_i\Learn>git commit -m "Первый код"
[master(root - commit) e000ffd]
Первый код
 Committer: Тябин Иван<tyabin_i@ItTopNSK.local>
Your name and email address were configured automatically based
on your username and hostname. Please check that they are accurate.
You can suppress this message by setting them explicitly.Run the
following command and follow the instructions in your editor to edit
your configuration file:

    git config --global --edit

After doing this, you may fix the identity used for this commit with:

    git commit --amend --reset-author

 1 file changed, 1 insertion(+)
 create mode 100644 NewFile.txt

C:\Users\tyabin_i\Learn>
C:\Users\tyabin_i\Learn>
C:\Users\tyabin_i\Learn>git log
commit e000ffda648a940ab9b7cb37df398d38847e838b(HEAD -> master)
Author: Тябин Иван<tyabin_i@ItTopNSK.local>
Date:   Thu Feb 19 19:00:43 2026 +0700

    Первый код

C:\Users\tyabin_i\Learn>git log --oneline
e000ffd (HEAD -> master) Первый код

C:\Users\tyabin_i\Learn>git log --graph
* commit e000ffda648a940ab9b7cb37df398d38847e838b(HEAD -> master)
  Author: Тябин Иван<tyabin_i@ItTopNSK.local>
  Date:   Thu Feb 19 19:00:43 2026 +0700

      Первый код

C:\Users\tyabin_i\Learn>rm NewFile.txt
"rm" не является внутренней или внешней
командой, исполняемой программой или пакетным файлом.

C:\Users\tyabin_i\Learn>rmf NewFile.txt
"rmf" не является внутренней или внешней
командой, исполняемой программой или пакетным файлом.

C:\Users\tyabin_i\Learn>rm NewFile.txt
"rm" не является внутренней или внешней
командой, исполняемой программой или пакетным файлом.

C:\Users\tyabin_i\Learn>rm -i NewFile.txt
"rm" не является внутренней или внешней
командой, исполняемой программой или пакетным файлом.

C:\Users\tyabin_i\Learn>echo "Добавили ещё строчек" > NewFile.txt

C:\Users\tyabin_i\Learn>git status
On branch master
Changes not staged for commit:
  (use "git add <file>..." to update what will be committed)
  (use "git restore <file>..." to discard changes in working directory)
        modified:   NewFile.txt

no changes added to commit(use "git add" and/or "git commit -a")

C:\Users\tyabin_i\Learn>echo "Добавили ещё других строчек" > NewFile.txt

C:\Users\tyabin_i\Learn>git status
On branch master
Changes not staged for commit:
  (use "git add <file>..." to update what will be committed)
  (use "git restore <file>..." to discard changes in working directory)
        modified:   NewFile.txt

no changes added to commit(use "git add" and/or "git commit -a")

C:\Users\tyabin_i\Learn>echo "Добавили ещё строчек" > NewFileТуц.txt

C:\Users\tyabin_i\Learn>git status
On branch master
Changes not staged for commit:
  (use "git add <file>..." to update what will be committed)
  (use "git restore <file>..." to discard changes in working directory)
        modified:   NewFile.txt

Untracked files:
  (use "git add <file>..." to include in what will be committed)
        "NewFile\320\242\321\203\321\206.txt"

no changes added to commit(use "git add" and/or "git commit -a")

C:\Users\tyabin_i\Learn>git add NewFile.txt

C:\Users\tyabin_i\Learn>git status
On branch master
Changes to be committed:
  (use "git restore --staged <file>..." to unstage)
        modified:   NewFile.txt

Untracked files:
  (use "git add <file>..." to include in what will be committed)
        "NewFile\320\242\321\203\321\206.txt"


C:\Users\tyabin_i\Learn>git commit -m "Добавил новый функционал"
[master 2e8de9d] Добавил новый функционал
 Committer: Тябин Иван<tyabin_i@ItTopNSK.local>
Your name and email address were configured automatically based
on your username and hostname. Please check that they are accurate.
You can suppress this message by setting them explicitly.Run the
following command and follow the instructions in your editor to edit
your configuration file:

    git config --global --edit

After doing this, you may fix the identity used for this commit with:

    git commit --amend --reset-author

 1 file changed, 1 insertion(+), 1 deletion(-)

C:\Users\tyabin_i\Learn>git log
commit 2e8de9d1f44db75359914f084d1f9d1089c4b14a(HEAD -> master)
Author: Тябин Иван<tyabin_i@ItTopNSK.local>
Date:   Thu Feb 19 19:09:52 2026 +0700

    Добавил новый функционал

commit e000ffda648a940ab9b7cb37df398d38847e838b
Author: Тябин Иван <tyabin_i @ItTopNSK.local>
Date:   Thu Feb 19 19:00:43 2026 +0700

    Первый код

C:\Users\tyabin_i\Learn>git status
On branch master
Untracked files:
  (use "git add <file>..." to include in what will be committed)
        "NewFile\320\242\321\203\321\206.txt"

nothing added to commit but untracked files present(use "git add" to track)

C:\Users\tyabin_i\Learn>git rm --cached NewFileТуц.txt
fatal: pathspec 'NewFileТуц.txt' did not match any files

C:\Users\tyabin_i\Learn>git rm NewFileТуц.txt
fatal: pathspec 'NewFileТуц.txt' did not match any files

C:\Users\tyabin_i\Learn>del NewFileТуц.txt

C:\Users\tyabin_i\Learn>git status
On branch master
nothing to commit, working tree clean

C:\Users\tyabin_i\Learn>git log
commit 2e8de9d1f44db75359914f084d1f9d1089c4b14a (HEAD -> master)
Author: Тябин Иван<tyabin_i@ItTopNSK.local>
Date:   Thu Feb 19 19:09:52 2026 +0700

    Добавил новый функционал

commit e000ffda648a940ab9b7cb37df398d38847e838b
Author: Тябин Иван <tyabin_i @ItTopNSK.local>
Date:   Thu Feb 19 19:00:43 2026 +0700

    Первый код

C:\Users\tyabin_i\Learn>git log --graph
* commit 2e8de9d1f44db75359914f084d1f9d1089c4b14a (HEAD -> master)
| Author: Тябин Иван<tyabin_i@ItTopNSK.local>
| Date:   Thu Feb 19 19:09:52 2026 +0700
|
|     Добавил новый функционал
|
* commit e000ffda648a940ab9b7cb37df398d38847e838b
  Author: Тябин Иван <tyabin_i @ItTopNSK.local>
  Date:   Thu Feb 19 19:00:43 2026 +0700

      Первый код

C:\Users\tyabin_i\Learn>git log --oneline
2e8de9d (HEAD -> master) Добавил новый функционал
e000ffd Первый код

C:\Users\tyabin_i\Learn>git reset --soft e000ffd

C:\Users\tyabin_i\Learn>git status
On branch master
Changes to be committed:
  (use "git restore --staged <file>..." to unstage)
        modified:   NewFile.txt


C:\Users\tyabin_i\Learn>git log
commit e000ffda648a940ab9b7cb37df398d38847e838b(HEAD -> master)
Author: Тябин Иван<tyabin_i@ItTopNSK.local>
Date:   Thu Feb 19 19:00:43 2026 +0700

    Первый код

C:\Users\tyabin_i\Learn>git commit -m "Ещё разок"
[master 5f10667] Ещё разок
 Committer: Тябин Иван <tyabin_i @ItTopNSK.local>
Your name and email address were configured automatically based
on your username and hostname. Please check that they are accurate.
You can suppress this message by setting them explicitly.Run the
following command and follow the instructions in your editor to edit
your configuration file:

    git config --global --edit

After doing this, you may fix the identity used for this commit with:

    git commit --amend --reset-author

 1 file changed, 1 insertion(+), 1 deletion(-)

C:\Users\tyabin_i\Learn>git log
commit 5f10667b319e9f7decb36f2224db4c834749dc07(HEAD -> master)
Author: Тябин Иван<tyabin_i@ItTopNSK.local>
Date:   Thu Feb 19 19:18:23 2026 +0700

    Ещё разок

commit e000ffda648a940ab9b7cb37df398d38847e838b
Author: Тябин Иван <tyabin_i @ItTopNSK.local>
Date:   Thu Feb 19 19:00:43 2026 +0700

    Первый код

C:\Users\tyabin_i\Learn>git log --oneline
5f10667 (HEAD -> master) Ещё разок
e000ffd Первый код

C:\Users\tyabin_i\Learn>git reset --hard e000ffd
HEAD is now at e000ffd Первый код

C:\Users\tyabin_i\Learn>git log
commit e000ffda648a940ab9b7cb37df398d38847e838b(HEAD -> master)
Author: Тябин Иван<tyabin_i@ItTopNSK.local>
Date:   Thu Feb 19 19:00:43 2026 +0700

    Первый код

C:\Users\tyabin_i\Learn>git status
On branch master
nothing to commit, working tree clean

C:\Users\tyabin_i\Learn>git diff

C:\Users\tyabin_i\Learn>