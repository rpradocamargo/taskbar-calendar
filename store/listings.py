# Microsoft Store listing text in every language the package declares.
# Partner Center: Store listings > (language). Screenshots: store/screenshots/<code>/*.png (1920x1080).
# shots: the three captions drawn on the screenshots. demo: invented meetings and calendar names shown in them.

URLS = dict(
    privacy="https://github.com/rpradocamargo/better-meeting-notifications/blob/main/PRIVACY.md",
    website="https://github.com/rpradocamargo/better-meeting-notifications",
    support="https://github.com/rpradocamargo/better-meeting-notifications/issues",
)
FULL_TRUST = (
    "This is a Win32 desktop app (.NET Framework 4.8). It needs full trust to place its small window on the Windows taskbar "
    "with standard Win32 window functions, and to receive the Google sign-in on a local loopback address. It runs without "
    "administrator rights, installs no services or drivers, and injects no code into other programs."
)
TEST_NOTES = (
    "No account is needed. On first start the settings window opens. Click 'Add link' and paste any https iCal address, for example "
    "https://calendar.google.com/calendar/ical/en.usa%23holiday%40group.v.calendar.google.com/public/basic.ics (it only has all-day "
    "events, which the app leaves out on purpose, so use a calendar with timed events to see a meeting). The next meeting appears at "
    "the left of the taskbar on the primary monitor; click it for the list, right-click it for the menu and to quit. "
    "'Connect Google' is optional and needs the user's own Google Cloud client."
)

LISTINGS = {
    "en": dict(
        short="See your next meeting on the Windows 11 taskbar, get a notification before it starts and join with one click. Works with Google Calendar and iCal links.",
        description="""Better Meeting Notifications puts your next meeting on the Windows 11 taskbar, with a live countdown, and shows a notification before it starts. Click Join and you're in the call.

HOW IT HELPS
- On the taskbar: the title, the countdown ("in 25m") and the start time, always visible in the empty space at the left.
- Before the meeting: a small notification with a Join button, from 15 minutes before to the moment it starts. You choose when. It doesn't interrupt your typing, and it waits while a presentation or a full-screen app is open.
- One click on the taskbar: your meetings for the next 14 days.
- Join Google Meet, Zoom, Microsoft Teams and Webex calls without looking for the link.

YOUR CALENDARS
- Add a Google Calendar with its private iCal link in about a minute, with no sign-in.
- Add several calendars and accounts: work, personal, shared. Switch each one on or off.
- Choose whether the taskbar follows one calendar or all of them.
- Other calendars that offer an https iCal (ICS) link work too.
- Advanced: connect a Google account with your own Google Cloud client, read-only.

LIGHT AND PRIVATE
- Under 1 MB, with no background services.
- No ads, no telemetry and no subscription. Your calendars go straight from their provider to your PC.
- Calendar links are stored encrypted for your Windows account.
- 10 languages, dark and light theme.
- Free and open source (MIT).

GOOD TO KNOW
Requires Windows 11. The meeting appears on the taskbar of the main monitor when there is room for it. All-day events and meetings you declined are left out. Calendars refresh every 5 minutes; Google may take longer to update calendar links after a change.

Not affiliated with Google, Microsoft, Zoom or Cisco. Their names are trademarks of their owners.""",
        features=["Next meeting and live countdown on the Windows 11 taskbar", "Notification before each meeting, at the time you choose", "One-click Join for Google Meet, Zoom, Teams and Webex", "Several Google Calendar accounts and iCal links", "List of meetings for the next 14 days", "Dark and light theme, 10 languages", "No ads, no telemetry, open source"],
        keywords=["meeting reminder", "taskbar calendar", "next meeting", "Google Calendar", "meeting countdown", "join meeting", "calendar notifications"],
        shots=["Your next meeting,\non the taskbar", "A notification\nbefore it starts", "All your calendars, dark or light"],
        demo=["Design review", "Weekly sync", "Product roadmap", "Dentist", "1:1", "Yoga", "Work", "Personal"],
    ),
    "es": dict(
        short="Ve tu próxima reunión en la barra de tareas de Windows 11, recibe un aviso antes de que empiece y únete con un clic. Funciona con Google Calendar y enlaces iCal.",
        description="""Better Meeting Notifications pone tu próxima reunión en la barra de tareas de Windows 11, con cuenta atrás, y te avisa antes de que empiece. Haz clic en Unirse y ya estás en la llamada.

CÓMO TE AYUDA
- En la barra de tareas: el título, la cuenta atrás ("en 25 min") y la hora de inicio, siempre a la vista en el espacio vacío de la izquierda.
- Antes de la reunión: una pequeña notificación con el botón Unirse, desde 15 minutos antes hasta el momento en que empieza. Tú eliges cuándo. No interrumpe lo que escribes y espera si hay una presentación o una aplicación a pantalla completa.
- Un clic en la barra de tareas: tus reuniones de los próximos 14 días.
- Únete a llamadas de Google Meet, Zoom, Microsoft Teams y Webex sin buscar el enlace.

TUS CALENDARIOS
- Añade un Google Calendar con su enlace iCal privado en cerca de un minuto, sin iniciar sesión.
- Añade varios calendarios y cuentas: trabajo, personal, compartidos. Activa o desactiva cada uno.
- Elige si la barra de tareas sigue un calendario o todos.
- También funcionan otros calendarios que ofrezcan un enlace iCal (ICS) https.
- Avanzado: conecta una cuenta de Google con tu propio cliente de Google Cloud, en solo lectura.

LIGERA Y PRIVADA
- Menos de 1 MB, sin servicios en segundo plano.
- Sin anuncios, sin telemetría y sin suscripción. Tus calendarios van directos de su proveedor a tu PC.
- Los enlaces se guardan cifrados para tu cuenta de Windows.
- 10 idiomas, tema oscuro y claro.
- Gratis y de código abierto (MIT).

CONVIENE SABER
Requiere Windows 11. La reunión aparece en la barra de tareas del monitor principal cuando hay espacio. No se muestran los eventos de todo el día ni las reuniones que rechazaste. Los calendarios se actualizan cada 5 minutos; Google puede tardar más en actualizar los enlaces tras un cambio.

Sin relación con Google, Microsoft, Zoom ni Cisco. Sus nombres son marcas de sus propietarios.""",
        features=["Próxima reunión y cuenta atrás en la barra de tareas de Windows 11", "Aviso antes de cada reunión, cuando tú elijas", "Únete con un clic a Google Meet, Zoom, Teams y Webex", "Varias cuentas de Google Calendar y enlaces iCal", "Lista de reuniones de los próximos 14 días", "Tema oscuro y claro, 10 idiomas", "Sin anuncios ni telemetría, código abierto"],
        keywords=["recordatorio de reuniones", "calendario barra de tareas", "próxima reunión", "Google Calendar", "cuenta atrás", "unirse a reunión", "avisos"],
        shots=["Tu próxima reunión,\nen la barra de tareas", "Un aviso antes\nde que empiece", "Todos tus calendarios, oscuro o claro"],
        demo=["Revisión de diseño", "Reunión semanal", "Plan de producto", "Dentista", "1:1", "Yoga", "Trabajo", "Personal"],
    ),
    "pt-BR": dict(
        short="Veja sua próxima reunião na barra de tarefas do Windows 11, receba um aviso antes de começar e entre com um clique. Funciona com Google Agenda e links iCal.",
        description="""O Better Meeting Notifications coloca sua próxima reunião na barra de tarefas do Windows 11, com contagem regressiva, e avisa você antes de começar. Clique em Entrar e pronto, você está na chamada.

COMO AJUDA
- Na barra de tarefas: o título, a contagem ("em 25min") e o horário de início, sempre visíveis no espaço vazio à esquerda.
- Antes da reunião: uma pequena notificação com o botão Entrar, de 15 minutos antes até o momento em que começa. Você escolhe quando. Ela não atrapalha o que você está digitando e espera se houver uma apresentação ou um app em tela cheia.
- Um clique na barra de tarefas: suas reuniões dos próximos 14 dias.
- Entre em chamadas do Google Meet, Zoom, Microsoft Teams e Webex sem procurar o link.

SUAS AGENDAS
- Adicione uma agenda do Google pelo link iCal privado em cerca de um minuto, sem fazer login.
- Adicione várias agendas e contas: trabalho, pessoal, compartilhadas. Ative ou desative cada uma.
- Escolha se a barra de tarefas segue uma agenda ou todas.
- Outros calendários que oferecem link iCal (ICS) https também funcionam.
- Avançado: conecte uma conta do Google com seu próprio cliente do Google Cloud, somente leitura.

LEVE E PRIVADO
- Menos de 1 MB, sem serviços em segundo plano.
- Sem anúncios, sem telemetria e sem assinatura. Suas agendas vão direto do provedor para o seu PC.
- Os links ficam criptografados para a sua conta do Windows.
- 10 idiomas, tema escuro e claro.
- Gratuito e de código aberto (MIT).

BOM SABER
Requer Windows 11. A reunião aparece na barra de tarefas do monitor principal quando há espaço. Eventos de dia inteiro e reuniões que você recusou não aparecem. As agendas atualizam a cada 5 minutos; o Google pode demorar mais para atualizar os links depois de uma mudança.

Sem relação com Google, Microsoft, Zoom ou Cisco. Os nomes são marcas de seus proprietários.""",
        features=["Próxima reunião e contagem regressiva na barra de tarefas do Windows 11", "Aviso antes de cada reunião, quando você escolher", "Entre com um clique no Google Meet, Zoom, Teams e Webex", "Várias contas do Google Agenda e links iCal", "Lista de reuniões dos próximos 14 dias", "Tema escuro e claro, 10 idiomas", "Sem anúncios nem telemetria, código aberto"],
        keywords=["lembrete de reunião", "agenda barra de tarefas", "próxima reunião", "Google Agenda", "contagem regressiva", "entrar na reunião", "avisos"],
        shots=["Sua próxima reunião,\nna barra de tarefas", "Um aviso antes\nde começar", "Todas as suas agendas, escuro ou claro"],
        demo=["Revisão de design", "Reunião semanal", "Roadmap do produto", "Dentista", "1:1", "Yoga", "Trabalho", "Pessoal"],
    ),
    "de": dict(
        short="Dein nächster Termin in der Taskleiste von Windows 11, mit Benachrichtigung vor dem Beginn und Beitritt per Klick. Für Google Kalender und iCal-Links.",
        description="""Better Meeting Notifications zeigt deinen nächsten Termin mit Countdown in der Taskleiste von Windows 11 und benachrichtigt dich vor dem Beginn. Ein Klick auf Beitreten, und du bist im Meeting.

SO HILFT DIR DIE APP
- In der Taskleiste: Titel, Countdown ("in 25 Min.") und Beginn, immer sichtbar auf der freien Fläche links.
- Vor dem Termin: eine kleine Benachrichtigung mit der Schaltfläche Beitreten, von 15 Minuten vorher bis zum Beginn. Du bestimmst, wann. Sie unterbricht dich nicht beim Tippen und wartet, solange eine Präsentation oder eine Vollbild-App läuft.
- Ein Klick in die Taskleiste: deine Termine der nächsten 14 Tage.
- Tritt Google Meet, Zoom, Microsoft Teams und Webex bei, ohne den Link zu suchen.

DEINE KALENDER
- Füge einen Google Kalender mit seinem privaten iCal-Link in etwa einer Minute hinzu, ohne Anmeldung.
- Mehrere Kalender und Konten: Arbeit, privat, geteilt. Jeder lässt sich ein- und ausschalten.
- Wähle, ob die Taskleiste einem Kalender oder allen folgt.
- Andere Kalender mit einem https-iCal-Link (ICS) funktionieren auch.
- Für Fortgeschrittene: Google-Konto mit eigenem Google Cloud-Client verbinden, nur Lesezugriff.

KLEIN UND PRIVAT
- Unter 1 MB, keine Hintergrunddienste.
- Keine Werbung, keine Telemetrie, kein Abo. Deine Kalender kommen direkt vom Anbieter auf deinen PC.
- Kalenderlinks werden für dein Windows-Konto verschlüsselt gespeichert.
- 10 Sprachen, dunkles und helles Design.
- Kostenlos und quelloffen (MIT).

GUT ZU WISSEN
Benötigt Windows 11. Der Termin erscheint in der Taskleiste des Hauptmonitors, wenn dort Platz ist. Ganztägige und abgelehnte Termine werden nicht angezeigt. Kalender werden alle 5 Minuten aktualisiert; Google braucht nach einer Änderung bei Kalenderlinks manchmal länger.

Keine Verbindung zu Google, Microsoft, Zoom oder Cisco. Deren Namen sind Marken ihrer Inhaber.""",
        features=["Nächster Termin mit Countdown in der Taskleiste von Windows 11", "Benachrichtigung vor jedem Termin, wann du willst", "Beitritt per Klick zu Google Meet, Zoom, Teams und Webex", "Mehrere Google Kalender-Konten und iCal-Links", "Liste der Termine der nächsten 14 Tage", "Dunkles und helles Design, 10 Sprachen", "Keine Werbung, keine Telemetrie, quelloffen"],
        keywords=["Meeting Erinnerung", "Kalender Taskleiste", "nächster Termin", "Google Kalender", "Termin Countdown", "Meeting beitreten", "Terminerinnerung"],
        shots=["Dein nächster Termin\nin der Taskleiste", "Eine Benachrichtigung\nvor dem Beginn", "Alle deine Kalender, dunkel oder hell"],
        demo=["Design-Review", "Wochenmeeting", "Produkt-Roadmap", "Zahnarzt", "1:1", "Yoga", "Arbeit", "Privat"],
    ),
    "fr": dict(
        short="Votre prochaine réunion dans la barre des tâches de Windows 11, une notification avant le début et l'accès en un clic. Compatible Google Agenda et liens iCal.",
        description="""Better Meeting Notifications affiche votre prochaine réunion dans la barre des tâches de Windows 11, avec un compte à rebours, et vous prévient avant le début. Cliquez sur Rejoindre et vous êtes en ligne.

CE QUE FAIT L'APPLICATION
- Dans la barre des tâches : le titre, le compte à rebours (« dans 25 min ») et l'heure de début, toujours visibles dans l'espace vide à gauche.
- Avant la réunion : une petite notification avec le bouton Rejoindre, de 15 minutes avant jusqu'au début. Vous choisissez quand. Elle n'interrompt pas votre saisie et attend si une présentation ou une application est en plein écran.
- Un clic dans la barre des tâches : vos réunions des 14 prochains jours.
- Rejoignez Google Meet, Zoom, Microsoft Teams et Webex sans chercher le lien.

VOS AGENDAS
- Ajoutez un agenda Google avec son lien iCal privé en une minute environ, sans connexion.
- Ajoutez plusieurs agendas et comptes : travail, personnel, partagés. Activez ou désactivez chacun.
- Choisissez si la barre des tâches suit un seul agenda ou tous.
- Les autres agendas proposant un lien iCal (ICS) https fonctionnent aussi.
- Avancé : connectez un compte Google avec votre propre client Google Cloud, en lecture seule.

LÉGÈRE ET PRIVÉE
- Moins de 1 Mo, sans service en arrière-plan.
- Sans publicité, sans télémétrie, sans abonnement. Vos agendas vont directement de leur fournisseur à votre PC.
- Les liens sont enregistrés chiffrés pour votre compte Windows.
- 10 langues, thème sombre et clair.
- Gratuite et open source (MIT).

BON À SAVOIR
Nécessite Windows 11. La réunion s'affiche dans la barre des tâches de l'écran principal s'il y a de la place. Les événements d'une journée entière et les réunions refusées ne sont pas affichés. Les agendas sont actualisés toutes les 5 minutes ; Google peut mettre plus de temps à mettre à jour les liens après une modification.

Sans lien avec Google, Microsoft, Zoom ou Cisco. Leurs noms sont des marques de leurs propriétaires.""",
        features=["Prochaine réunion et compte à rebours dans la barre des tâches de Windows 11", "Notification avant chaque réunion, au moment choisi", "Rejoignez Google Meet, Zoom, Teams et Webex en un clic", "Plusieurs comptes Google Agenda et liens iCal", "Liste des réunions des 14 prochains jours", "Thème sombre et clair, 10 langues", "Sans publicité ni télémétrie, open source"],
        keywords=["rappel de réunion", "agenda barre des tâches", "prochaine réunion", "Google Agenda", "compte à rebours", "rejoindre réunion", "notifications"],
        shots=["Votre prochaine réunion\ndans la barre des tâches", "Une notification\navant le début", "Tous vos agendas, sombre ou clair"],
        demo=["Revue de design", "Point hebdo", "Feuille de route", "Dentiste", "1:1", "Yoga", "Travail", "Personnel"],
    ),
    "it": dict(
        short="La tua prossima riunione sulla barra delle applicazioni di Windows 11, con un avviso prima dell'inizio e accesso con un clic. Per Google Calendar e link iCal.",
        description="""Better Meeting Notifications mette la tua prossima riunione sulla barra delle applicazioni di Windows 11, con il conto alla rovescia, e ti avvisa prima che inizi. Fai clic su Partecipa e sei in chiamata.

COME TI AIUTA
- Sulla barra delle applicazioni: il titolo, il conto alla rovescia ("tra 25 min") e l'ora di inizio, sempre visibili nello spazio vuoto a sinistra.
- Prima della riunione: una piccola notifica con il pulsante Partecipa, da 15 minuti prima fino all'inizio. Scegli tu quando. Non interrompe ciò che scrivi e aspetta se è aperta una presentazione o un'app a schermo intero.
- Un clic sulla barra: le tue riunioni dei prossimi 14 giorni.
- Partecipa a Google Meet, Zoom, Microsoft Teams e Webex senza cercare il link.

I TUOI CALENDARI
- Aggiungi un Google Calendar con il suo link iCal privato in circa un minuto, senza accesso.
- Aggiungi più calendari e account: lavoro, personale, condivisi. Attiva o disattiva ciascuno.
- Scegli se la barra segue un calendario o tutti.
- Funzionano anche altri calendari che offrono un link iCal (ICS) https.
- Avanzato: collega un account Google con il tuo client Google Cloud, in sola lettura.

LEGGERA E PRIVATA
- Meno di 1 MB, senza servizi in background.
- Niente pubblicità, telemetria o abbonamenti. I calendari arrivano direttamente dal fornitore al tuo PC.
- I link sono salvati cifrati per il tuo account Windows.
- 10 lingue, tema scuro e chiaro.
- Gratuita e open source (MIT).

BUONO A SAPERSI
Richiede Windows 11. La riunione appare sulla barra del monitor principale quando c'è spazio. Gli eventi di un giorno intero e le riunioni rifiutate non vengono mostrati. I calendari si aggiornano ogni 5 minuti; Google può impiegare di più ad aggiornare i link dopo una modifica.

Nessun legame con Google, Microsoft, Zoom o Cisco. I nomi sono marchi dei rispettivi proprietari.""",
        features=["Prossima riunione e conto alla rovescia sulla barra di Windows 11", "Avviso prima di ogni riunione, quando vuoi tu", "Partecipa con un clic a Google Meet, Zoom, Teams e Webex", "Più account Google Calendar e link iCal", "Elenco delle riunioni dei prossimi 14 giorni", "Tema scuro e chiaro, 10 lingue", "Niente pubblicità né telemetria, open source"],
        keywords=["promemoria riunioni", "calendario barra applicazioni", "prossima riunione", "Google Calendar", "conto alla rovescia", "partecipa riunione", "notifiche"],
        shots=["La prossima riunione,\nsulla barra", "Un avviso prima\ndell'inizio", "Tutti i tuoi calendari, scuro o chiaro"],
        demo=["Revisione design", "Riunione settimanale", "Roadmap prodotto", "Dentista", "1:1", "Yoga", "Lavoro", "Personale"],
    ),
    "ru": dict(
        short="Следующая встреча на панели задач Windows 11, уведомление перед началом и подключение одним нажатием. Работает с Google Календарём и ссылками iCal.",
        description="""Better Meeting Notifications показывает следующую встречу с обратным отсчётом на панели задач Windows 11 и уведомляет перед её началом. Нажмите «Подключиться», и вы на звонке.

ЧЕМ ПОМОГАЕТ
- На панели задач: название, обратный отсчёт («через 25 мин») и время начала всегда видны на свободном месте слева.
- Перед встречей: небольшое уведомление с кнопкой «Подключиться», от 15 минут до момента начала. Время выбираете вы. Оно не мешает печатать и ждёт, пока открыта презентация или полноэкранное приложение.
- Одно нажатие на панели задач: встречи на ближайшие 14 дней.
- Подключайтесь к Google Meet, Zoom, Microsoft Teams и Webex, не разыскивая ссылку.

ВАШИ КАЛЕНДАРИ
- Добавьте Google Календарь по закрытой ссылке iCal примерно за минуту, без входа в аккаунт.
- Несколько календарей и аккаунтов: рабочий, личный, общие. Каждый можно включить или выключить.
- Выберите, следить за одним календарём или за всеми.
- Подойдут и другие календари со ссылкой iCal (ICS) https.
- Для опытных: подключение аккаунта Google через собственный клиент Google Cloud, только чтение.

ЛЁГКОЕ И ПРИВАТНОЕ
- Меньше 1 МБ, без фоновых служб.
- Без рекламы, телеметрии и подписки. Календари поступают напрямую от поставщика на ваш ПК.
- Ссылки хранятся в зашифрованном виде для вашей учётной записи Windows.
- 10 языков, тёмная и светлая тема.
- Бесплатно, открытый исходный код (MIT).

ПОЛЕЗНО ЗНАТЬ
Требуется Windows 11. Встреча видна на панели задач основного монитора, если там есть место. События на весь день и отклонённые встречи не показываются. Календари обновляются каждые 5 минут; Google может обновлять ссылки дольше.

Не связано с Google, Microsoft, Zoom и Cisco. Их названия являются товарными знаками владельцев.""",
        features=["Следующая встреча и обратный отсчёт на панели задач Windows 11", "Уведомление перед каждой встречей в выбранное время", "Подключение к Google Meet, Zoom, Teams и Webex одним нажатием", "Несколько аккаунтов Google Календаря и ссылки iCal", "Список встреч на ближайшие 14 дней", "Тёмная и светлая тема, 10 языков", "Без рекламы и телеметрии, открытый код"],
        keywords=["напоминание о встрече", "календарь панель задач", "следующая встреча", "Google Календарь", "обратный отсчёт", "уведомления календаря", "совещание"],
        shots=["Следующая встреча\nна панели задач", "Уведомление\nперед началом", "Все календари, тёмная или светлая тема"],
        demo=["Обзор дизайна", "Еженедельная встреча", "План продукта", "Стоматолог", "1:1", "Йога", "Работа", "Личный"],
    ),
    "ja": dict(
        short="次の会議を Windows 11 のタスクバーに表示し、開始前に通知。ワンクリックで参加できます。Google カレンダーと iCal リンクに対応。",
        description="""Better Meeting Notifications は、次の会議をカウントダウン付きで Windows 11 のタスクバーに表示し、開始前に通知します。「参加」をクリックすれば、すぐに通話に入れます。

できること
- タスクバー: 会議名、残り時間（「25分後」）、開始時刻を左側の空きスペースに常に表示します。
- 会議の前: 「参加」ボタン付きの小さな通知を表示します。15 分前から開始時刻まで、タイミングを選べます。入力の邪魔をせず、プレゼンテーションや全画面アプリの使用中は待機します。
- タスクバーをクリック: 今後 14 日間の会議を一覧表示します。
- Google Meet、Zoom、Microsoft Teams、Webex に、リンクを探さずに参加できます。

カレンダー
- Google カレンダーを非公開の iCal リンクで約 1 分で追加できます。サインインは不要です。
- 仕事、個人、共有など、複数のカレンダーとアカウントを追加し、個別にオン・オフできます。
- タスクバーに表示するカレンダーを 1 つにするか、すべてにするかを選べます。
- https の iCal（ICS）リンクがある、ほかのカレンダーも使えます。
- 上級者向け: 自分の Google Cloud クライアントで Google アカウントを接続できます（読み取り専用）。

軽量でプライベート
- 1 MB 未満。バックグラウンド サービスはありません。
- 広告、テレメトリ、サブスクリプションはありません。カレンダーは提供元から直接 PC に届きます。
- リンクは Windows アカウント用に暗号化して保存します。
- 10 言語、ダークとライトのテーマ。
- 無料のオープンソース（MIT）。

ご確認ください
Windows 11 が必要です。会議は、空きスペースがある場合にメイン モニターのタスクバーに表示されます。終日の予定と辞退した会議は表示しません。カレンダーは 5 分ごとに更新します。変更後、Google 側のリンクの更新に時間がかかることがあります。

Google、Microsoft、Zoom、Cisco とは関係ありません。各名称は各社の商標です。""",
        features=["次の会議とカウントダウンを Windows 11 のタスクバーに表示", "会議の前に、選んだタイミングで通知", "Google Meet、Zoom、Teams、Webex にワンクリックで参加", "複数の Google カレンダー アカウントと iCal リンク", "今後 14 日間の会議一覧", "ダークとライトのテーマ、10 言語", "広告とテレメトリなし、オープンソース"],
        keywords=["会議 通知", "タスクバー カレンダー", "次の会議", "Google カレンダー", "会議 リマインダー", "カウントダウン", "予定 通知"],
        shots=["次の会議を\nタスクバーに", "始まる前に\nお知らせ", "すべてのカレンダーを、ダークでもライトでも"],
        demo=["デザインレビュー", "週次ミーティング", "製品ロードマップ", "歯医者", "1on1", "ヨガ", "仕事", "個人"],
    ),
    "ko": dict(
        short="Windows 11 작업 표시줄에서 다음 회의를 확인하고, 시작 전에 알림을 받고, 클릭 한 번으로 참가하세요. Google 캘린더와 iCal 링크를 지원합니다.",
        description="""Better Meeting Notifications는 다음 회의를 카운트다운과 함께 Windows 11 작업 표시줄에 표시하고 시작 전에 알려 줍니다. '참가'를 클릭하면 바로 통화에 들어갑니다.

주요 기능
- 작업 표시줄: 왼쪽 빈 공간에 제목, 남은 시간('25분 후'), 시작 시간이 항상 표시됩니다.
- 회의 전: '참가' 버튼이 있는 작은 알림이 나타납니다. 15분 전부터 시작 시점까지 원하는 때를 고를 수 있습니다. 입력을 방해하지 않으며, 프레젠테이션이나 전체 화면 앱을 사용하는 동안에는 기다립니다.
- 작업 표시줄 클릭: 앞으로 14일간의 회의 목록을 봅니다.
- 링크를 찾지 않고 Google Meet, Zoom, Microsoft Teams, Webex에 참가하세요.

캘린더
- 비공개 iCal 링크로 Google 캘린더를 약 1분 만에 추가합니다. 로그인이 필요 없습니다.
- 업무, 개인, 공유 등 여러 캘린더와 계정을 추가하고 각각 켜거나 끌 수 있습니다.
- 작업 표시줄에 한 캘린더만 표시할지 모두 표시할지 선택하세요.
- https iCal(ICS) 링크를 제공하는 다른 캘린더도 사용할 수 있습니다.
- 고급: 본인의 Google Cloud 클라이언트로 Google 계정을 읽기 전용으로 연결합니다.

가볍고 안전하게
- 1MB 미만이며 백그라운드 서비스가 없습니다.
- 광고, 원격 분석, 구독이 없습니다. 캘린더는 제공업체에서 PC로 바로 전달됩니다.
- 링크는 Windows 계정용으로 암호화되어 저장됩니다.
- 10개 언어, 다크 및 라이트 테마.
- 무료 오픈 소스(MIT).

참고 사항
Windows 11이 필요합니다. 공간이 있을 때 주 모니터의 작업 표시줄에 회의가 표시됩니다. 종일 일정과 거절한 회의는 표시되지 않습니다. 캘린더는 5분마다 새로 고쳐지며, 변경 후 Google의 링크 업데이트는 더 오래 걸릴 수 있습니다.

Google, Microsoft, Zoom, Cisco와 관련이 없습니다. 각 이름은 해당 소유자의 상표입니다.""",
        features=["Windows 11 작업 표시줄에 다음 회의와 카운트다운 표시", "원하는 시점에 회의 전 알림", "Google Meet, Zoom, Teams, Webex에 클릭 한 번으로 참가", "여러 Google 캘린더 계정과 iCal 링크", "앞으로 14일간의 회의 목록", "다크 및 라이트 테마, 10개 언어", "광고와 원격 분석 없음, 오픈 소스"],
        keywords=["회의 알림", "작업 표시줄 캘린더", "다음 회의", "Google 캘린더", "회의 카운트다운", "회의 참가", "일정 알림"],
        shots=["다음 회의를\n작업 표시줄에서", "시작하기 전에\n알림", "모든 캘린더를 다크 또는 라이트로"],
        demo=["디자인 리뷰", "주간 회의", "제품 로드맵", "치과", "1:1", "요가", "업무", "개인"],
    ),
    "zh-Hans": dict(
        short="在 Windows 11 任务栏上查看下一个会议，开始前收到通知，一键加入。支持 Google 日历和 iCal 链接。",
        description="""Better Meeting Notifications 在 Windows 11 任务栏上显示下一个会议和倒计时，并在开始前通知你。点击“加入”即可进入通话。

它能做什么
- 任务栏：在左侧空白处始终显示会议名称、倒计时（“25分钟后”）和开始时间。
- 会议前：显示带“加入”按钮的小通知，可选择从提前 15 分钟到开始时提醒。它不会打断你的输入，在演示或全屏应用运行时会等待。
- 点击任务栏：查看未来 14 天的会议。
- 无需查找链接即可加入 Google Meet、Zoom、Microsoft Teams 和 Webex。

你的日历
- 使用私密 iCal 链接，约一分钟即可添加 Google 日历，无需登录。
- 可添加多个日历和帐号：工作、个人、共享，并可分别开启或关闭。
- 选择任务栏显示一个日历还是全部日历。
- 提供 https iCal (ICS) 链接的其他日历也可使用。
- 高级：使用你自己的 Google Cloud 客户端以只读方式连接 Google 帐号。

轻巧且私密
- 不到 1 MB，没有后台服务。
- 无广告、无遥测、无订阅。日历直接从提供方传到你的电脑。
- 链接针对你的 Windows 帐户加密保存。
- 10 种语言，深色和浅色主题。
- 免费开源 (MIT)。

须知
需要 Windows 11。主显示器的任务栏有空间时会显示会议。全天活动和你已拒绝的会议不会显示。日历每 5 分钟刷新一次；更改后，Google 更新日历链接可能需要更长时间。

与 Google、Microsoft、Zoom 或 Cisco 无关。其名称为各自所有者的商标。""",
        features=["在 Windows 11 任务栏显示下一个会议和倒计时", "在你选择的时间发出会议通知", "一键加入 Google Meet、Zoom、Teams 和 Webex", "多个 Google 日历帐号和 iCal 链接", "未来 14 天的会议列表", "深色和浅色主题，10 种语言", "无广告、无遥测、开源"],
        keywords=["会议提醒", "任务栏日历", "下一个会议", "Google 日历", "会议倒计时", "加入会议", "日程通知"],
        shots=["下一个会议，\n就在任务栏上", "开始前\n收到通知", "所有日历，深色或浅色"],
        demo=["设计评审", "每周例会", "产品路线图", "看牙医", "一对一", "瑜伽", "工作", "个人"],
    ),
}

if __name__ == "__main__":  # the limits Partner Center enforces
    for code, x in LISTINGS.items():
        assert len(x["short"]) <= 270 and len(x["description"]) <= 10000, code
        assert len(x["features"]) <= 20 and all(len(f) <= 200 for f in x["features"]), code
        assert len(x["keywords"]) <= 7 and all(len(k) <= 40 for k in x["keywords"]), code
        assert sum(len(k.split()) for k in x["keywords"]) <= 21, (code, sum(len(k.split()) for k in x["keywords"]))
    print("ok", len(LISTINGS))
