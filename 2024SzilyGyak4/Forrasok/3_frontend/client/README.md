ANGULAR PROJEKT LÉTREHOZÁSA AZ ALAPOKTÓL - ÚTMUTATÓ

Visual Studio Code használata: Ha nincs, telepítsd.

Git Bash telepítése: Töltsd le és telepítsd innen: https://git-scm.com/install/windows

Munkakörnyezet előkészítése: Hozz létre egy üres mappát a gépeden, ahol a projektjeidet fogod tárolni.

Node.js verzió ellenőrzése: Nyiss egy terminált (pl. Git Bash) és írd be: node -v

Angular CLI telepítése: Ha még nem tetted meg, telepítsd globálisan (ezt csak egyszer kell gépenként): npm install -g @angular/cli

Az új projekt létrehozása: Lépj be a létrehozott mappába: cd mappaneve

Indítsd el a projekt létrehozását: ng new projekt-neve

A projekt elindítása: A fejlesztői szerver indításához és az oldal automatikus megnyitásához: ng serve --open

Tailwind CSS beállítása: A legújabb Angular verziókban a Tailwind már választható opció a telepítéskor. Győződj meg róla, hogy az src/styles.css fájlban szerepel az alábbi sor:

@import 'tailwindcss';

Fontos! Ha az 1_feladat-hoz hasonló backended van, akkor azon az endpointon lehet összekapcsolni a kettőt, amit kiír a backend nekünk pl. a konzolon. (5177)

Kész! Most már elkezdheted a fejlesztést a VS Code-ban.
