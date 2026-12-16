# Microsoft Store listing text in every language the package declares.
# Product name in every language: Taskbar Calendar for Google Calendar
# Partner Center: Store listings > (language). Screenshots: store/screenshots/<code>/*.png (1920x1080).
# shots: the three captions drawn on the screenshots. demo: invented meetings and calendar names shown in them.

URLS = dict(
    privacy="https://github.com/rpradocamargo/taskbar-calendar/blob/main/PRIVACY.md",
    website="https://github.com/rpradocamargo/taskbar-calendar",
    support="https://github.com/rpradocamargo/taskbar-calendar/issues",
)
FULL_TRUST = (
    "This is a Win32 desktop app (.NET Framework 4.8). It needs full trust to place its small window on the Windows taskbar "
    "with standard Win32 window functions, and to receive the Google sign-in on a local loopback address. It runs without "
    "administrator rights, installs no services or drivers, and injects no code into other programs."
)
TEST_NOTES = (
    "On first start the settings window opens. Click 'Connect Google', choose any Google account in the browser and allow read-only "
    "calendar access. The next meeting with a start time appears at the left of the taskbar on the primary monitor (all-day events are "
    "left out on purpose); click it for the list, right-click it for the menu and to quit. Without a Google account: click 'Add link' "
    "and paste any https iCal address that has timed events."
)

LISTINGS = {
    "en": dict(
        short="See your next Google Calendar meeting on the Windows 11 taskbar, next to the weather. A toast notification pops up before it starts, with a Join button for Google Meet, Zoom and Teams.",
        description="""Windows 11 doesn't show your next Google Calendar meeting on the taskbar. Taskbar Calendar does: the title and a live countdown sit at the left, next to the weather, and a toast notification pops up before the meeting starts. Click Join and you're in the call.

Made for people who use Google Calendar on Windows, with a personal Gmail account or Google Workspace at work.

HOW IT HELPS
- On the taskbar: the title, the countdown ("in 25m") and the start time, always visible at the left, next to the weather.
- Before the meeting: a small notification with a Join button, from 15 minutes before to the moment it starts. You choose when. It doesn't interrupt your typing, and it waits while a presentation or a full-screen app is open.
- One click on the taskbar: your meetings for the next 14 days.
- Join Google Meet, Zoom, Microsoft Teams and Webex calls without looking for the link.

YOUR CALENDARS
- Connect Google: your browser opens, you choose the account and you're done. Read-only access.
- Add several calendars and accounts: work, personal, shared. Switch each one on or off.
- Choose whether the taskbar follows one calendar or all of them.
- No sign-in? Add a calendar with its private iCal link. Other calendars with an https iCal (ICS) link work too.

LIGHT AND PRIVATE
- Under 1 MB, with no background services.
- No ads, no telemetry and no subscription. Your calendars go straight from their provider to your PC.
- Calendar links are stored encrypted for your Windows account.
- 10 languages, dark and light theme.
- One small price, no subscription: a coffee for the developer. Open source (MIT).

GOOGLE'S WARNING WHEN YOU CONNECT
Google is still to verify this app, so it may show a warning when you connect your account. To continue, choose Advanced and then Go to Taskbar Calendar. If in doubt, check the source code on GitHub before you connect. The warning goes away once Google verifies the app, which can take from a few weeks to several months.

GOOD TO KNOW
Requires Windows 11. The meeting appears on the taskbar of the main monitor when there is room for it. All-day events and meetings you declined are left out. Calendars refresh every 5 minutes; Google may take longer to update calendar links after a change.

Google Calendar, Google Meet, Google Workspace and Gmail are trademarks of Google LLC. Taskbar Calendar is an independent app, not affiliated with Google, Microsoft, Zoom or Cisco.""",
        features=["Next meeting and live countdown on the Windows 11 taskbar", "Notification before each meeting, at the time you choose", "One-click Join for Google Meet, Zoom, Teams and Webex", "Several Google Calendar accounts and iCal links", "List of meetings for the next 14 days", "Dark and light theme, 10 languages", "No ads, no telemetry, open source"],
        keywords=["taskbar calendar", "meeting reminder", "next meeting", "calendar widget", "meeting countdown", "join meeting", "toast notifications"],
        shots=["Your next meeting,\non the taskbar", "A notification\nbefore it starts", "All your calendars, dark or light"],
        demo=["Design review", "Weekly sync", "Product roadmap", "Dentist", "1:1", "Yoga", "Work", "Personal"],
    ),
    "es": dict(
        short="Tu próxima reunión de Google Calendar en la barra de tareas de Windows 11, junto al tiempo. Un aviso emergente te llega antes de que empiece, con botón para unirte a Google Meet, Zoom y Teams.",
        description="""Windows 11 no muestra tu próxima reunión de Google Calendar en la barra de tareas. Taskbar Calendar sí: el título y la cuenta atrás aparecen a la izquierda, junto al tiempo, y recibes una notificación emergente antes de que empiece. Haz clic en Unirse y ya estás en la llamada.

Pensada para quienes usan Google Calendar en Windows, con una cuenta personal de Gmail o con Google Workspace en el trabajo.

CÓMO TE AYUDA
- En la barra de tareas: el título, la cuenta atrás ("en 25 min") y la hora de inicio, siempre a la vista a la izquierda, junto al tiempo.
- Antes de la reunión: una pequeña notificación con el botón Unirse, desde 15 minutos antes hasta el momento en que empieza. Tú eliges cuándo. No interrumpe lo que escribes y espera si hay una presentación o una aplicación a pantalla completa.
- Un clic en la barra de tareas: tus reuniones de los próximos 14 días.
- Únete a llamadas de Google Meet, Zoom, Microsoft Teams y Webex sin buscar el enlace.

TUS CALENDARIOS
- Conectar Google: se abre el navegador, eliges la cuenta y listo. Acceso de solo lectura.
- Añade varios calendarios y cuentas: trabajo, personal, compartidos. Activa o desactiva cada uno.
- Elige si la barra de tareas sigue un calendario o todos.
- ¿Sin iniciar sesión? Añade un calendario con su enlace iCal privado. También funcionan otros calendarios con un enlace iCal (ICS) https.

LIGERA Y PRIVADA
- Menos de 1 MB, sin servicios en segundo plano.
- Sin anuncios, sin telemetría y sin suscripción. Tus calendarios van directos de su proveedor a tu PC.
- Los enlaces se guardan cifrados para tu cuenta de Windows.
- 10 idiomas, tema oscuro y claro.
- Un precio pequeño y único, sin suscripción: un café para el desarrollador. Código abierto (MIT).

AVISO DE GOOGLE AL CONECTAR
Google aún no ha verificado esta aplicación, así que puede mostrar un aviso al conectar tu cuenta. Para continuar, elige Configuración avanzada y después Ir a Taskbar Calendar. Si tienes dudas, revisa el código fuente en GitHub antes de conectar. El aviso desaparecerá cuando Google verifique la aplicación, lo que puede tardar entre unas semanas y varios meses.

CONVIENE SABER
Requiere Windows 11. La reunión aparece en la barra de tareas del monitor principal cuando hay espacio. No se muestran los eventos de todo el día ni las reuniones que rechazaste. Los calendarios se actualizan cada 5 minutos; Google puede tardar más en actualizar los enlaces tras un cambio.

Google Calendar, Google Meet, Google Workspace y Gmail son marcas de Google LLC. Taskbar Calendar es una aplicación independiente, sin relación con Google, Microsoft, Zoom ni Cisco.""",
        features=["Próxima reunión y cuenta atrás en la barra de tareas de Windows 11", "Aviso antes de cada reunión, cuando tú elijas", "Únete con un clic a Google Meet, Zoom, Teams y Webex", "Varias cuentas de Google Calendar y enlaces iCal", "Lista de reuniones de los próximos 14 días", "Tema oscuro y claro, 10 idiomas", "Sin anuncios ni telemetría, código abierto"],
        keywords=["calendario barra de tareas", "recordatorio de reuniones", "próxima reunión", "widget de calendario", "cuenta atrás", "unirse a reunión", "avisos"],
        shots=["Tu próxima reunión,\nen la barra de tareas", "Un aviso antes\nde que empiece", "Todos tus calendarios, oscuro o claro"],
        demo=["Revisión de diseño", "Reunión semanal", "Plan de producto", "Dentista", "1:1", "Yoga", "Trabajo", "Personal"],
    ),
    "pt-BR": dict(
        short="Sua próxima reunião do Google Agenda na barra de tarefas do Windows 11, ao lado da previsão do tempo. Um aviso aparece antes de começar, com botão para entrar no Google Meet, Zoom e Teams.",
        description="""O Windows 11 não mostra sua próxima reunião do Google Agenda na barra de tarefas. O Taskbar Calendar mostra: o título e a contagem regressiva ficam à esquerda, ao lado da previsão do tempo, e uma notificação aparece na tela antes de começar. Clique em Entrar e pronto, você está na chamada.

Feito para quem usa o Google Agenda no Windows, com uma conta pessoal do Gmail ou com o Google Workspace no trabalho.

COMO AJUDA
- Na barra de tarefas: o título, a contagem ("em 25min") e o horário de início, sempre visíveis à esquerda, ao lado da previsão do tempo.
- Antes da reunião: uma pequena notificação com o botão Entrar, de 15 minutos antes até o momento em que começa. Você escolhe quando. Ela não atrapalha o que você está digitando e espera se houver uma apresentação ou um app em tela cheia.
- Um clique na barra de tarefas: suas reuniões dos próximos 14 dias.
- Entre em chamadas do Google Meet, Zoom, Microsoft Teams e Webex sem procurar o link.

SUAS AGENDAS
- Conectar Google: o navegador abre, você escolhe a conta e pronto. Acesso somente leitura.
- Adicione várias agendas e contas: trabalho, pessoal, compartilhadas. Ative ou desative cada uma.
- Escolha se a barra de tarefas segue uma agenda ou todas.
- Sem login? Adicione uma agenda pelo link iCal privado. Outros calendários com link iCal (ICS) https também funcionam.

LEVE E PRIVADO
- Menos de 1 MB, sem serviços em segundo plano.
- Sem anúncios, sem telemetria e sem assinatura. Suas agendas vão direto do provedor para o seu PC.
- Os links ficam criptografados para a sua conta do Windows.
- 10 idiomas, tema escuro e claro.
- Um preço pequeno e único, sem assinatura: um café para o desenvolvedor. Código aberto (MIT).

AVISO DO GOOGLE AO CONECTAR
O Google ainda não verificou este app, então pode aparecer um aviso ao conectar sua conta. Para continuar, escolha Avançado e depois Acessar Taskbar Calendar. Em caso de dúvida, confira o código-fonte no GitHub antes de conectar. O aviso some depois que o Google verificar o app, o que pode levar de algumas semanas a vários meses.

BOM SABER
Requer Windows 11. A reunião aparece na barra de tarefas do monitor principal quando há espaço. Eventos de dia inteiro e reuniões que você recusou não aparecem. As agendas atualizam a cada 5 minutos; o Google pode demorar mais para atualizar os links depois de uma mudança.

Google Agenda, Google Meet, Google Workspace e Gmail são marcas da Google LLC. O Taskbar Calendar é um app independente, sem relação com Google, Microsoft, Zoom ou Cisco.""",
        features=["Próxima reunião e contagem regressiva na barra de tarefas do Windows 11", "Aviso antes de cada reunião, quando você escolher", "Entre com um clique no Google Meet, Zoom, Teams e Webex", "Várias contas do Google Agenda e links iCal", "Lista de reuniões dos próximos 14 dias", "Tema escuro e claro, 10 idiomas", "Sem anúncios nem telemetria, código aberto"],
        keywords=["agenda barra de tarefas", "lembrete de reunião", "próxima reunião", "widget de agenda", "contagem regressiva", "entrar na reunião", "avisos"],
        shots=["Sua próxima reunião,\nna barra de tarefas", "Um aviso antes\nde começar", "Todas as suas agendas, escuro ou claro"],
        demo=["Revisão de design", "Reunião semanal", "Roadmap do produto", "Dentista", "1:1", "Yoga", "Trabalho", "Pessoal"],
    ),
    "de": dict(
        short="Dein nächster Termin aus Google Kalender in der Taskleiste von Windows 11, neben dem Wetter. Vor dem Beginn erscheint eine Benachrichtigung mit Beitreten-Schaltfläche für Google Meet, Zoom und Teams.",
        description="""Windows 11 zeigt deinen nächsten Termin aus Google Kalender nicht in der Taskleiste. Taskbar Calendar schon: Titel und Countdown stehen links neben dem Wetter, und vor dem Beginn erscheint eine Popup-Benachrichtigung. Ein Klick auf Beitreten, und du bist im Meeting.

Für alle, die Google Kalender unter Windows nutzen, ob mit privatem Gmail-Konto oder mit Google Workspace bei der Arbeit.

SO HILFT DIR DIE APP
- In der Taskleiste: Titel, Countdown ("in 25 Min.") und Beginn, immer sichtbar links neben dem Wetter.
- Vor dem Termin: eine kleine Benachrichtigung mit der Schaltfläche Beitreten, von 15 Minuten vorher bis zum Beginn. Du bestimmst, wann. Sie unterbricht dich nicht beim Tippen und wartet, solange eine Präsentation oder eine Vollbild-App läuft.
- Ein Klick in die Taskleiste: deine Termine der nächsten 14 Tage.
- Tritt Google Meet, Zoom, Microsoft Teams und Webex bei, ohne den Link zu suchen.

DEINE KALENDER
- Google verbinden: Der Browser öffnet sich, du wählst das Konto, fertig. Nur Lesezugriff.
- Mehrere Kalender und Konten: Arbeit, privat, geteilt. Jeder lässt sich ein- und ausschalten.
- Wähle, ob die Taskleiste einem Kalender oder allen folgt.
- Ohne Anmeldung? Füge einen Kalender mit seinem privaten iCal-Link hinzu. Andere Kalender mit einem https-iCal-Link (ICS) funktionieren auch.

KLEIN UND PRIVAT
- Unter 1 MB, keine Hintergrunddienste.
- Keine Werbung, keine Telemetrie, kein Abo. Deine Kalender kommen direkt vom Anbieter auf deinen PC.
- Kalenderlinks werden für dein Windows-Konto verschlüsselt gespeichert.
- 10 Sprachen, dunkles und helles Design.
- Ein kleiner, einmaliger Preis ohne Abo: ein Kaffee für den Entwickler. Quelloffen (MIT).

HINWEIS VON GOOGLE BEIM VERBINDEN
Google hat diese App noch nicht überprüft und zeigt beim Verbinden deines Kontos möglicherweise eine Warnung. Wähle zum Fortfahren Erweitert und dann Taskbar Calendar öffnen. Im Zweifel sieh dir vor dem Verbinden den Quellcode auf GitHub an. Die Warnung verschwindet, sobald Google die App überprüft hat; das kann einige Wochen bis mehrere Monate dauern.

GUT ZU WISSEN
Benötigt Windows 11. Der Termin erscheint in der Taskleiste des Hauptmonitors, wenn dort Platz ist. Ganztägige und abgelehnte Termine werden nicht angezeigt. Kalender werden alle 5 Minuten aktualisiert; Google braucht nach einer Änderung bei Kalenderlinks manchmal länger.

Google Kalender, Google Meet, Google Workspace und Gmail sind Marken von Google LLC. Taskbar Calendar ist eine unabhängige App ohne Verbindung zu Google, Microsoft, Zoom oder Cisco.""",
        features=["Nächster Termin mit Countdown in der Taskleiste von Windows 11", "Benachrichtigung vor jedem Termin, wann du willst", "Beitritt per Klick zu Google Meet, Zoom, Teams und Webex", "Mehrere Google Kalender-Konten und iCal-Links", "Liste der Termine der nächsten 14 Tage", "Dunkles und helles Design, 10 Sprachen", "Keine Werbung, keine Telemetrie, quelloffen"],
        keywords=["Kalender Taskleiste", "Meeting Erinnerung", "nächster Termin", "Kalender Widget", "Termin Countdown", "Meeting beitreten", "Terminerinnerung"],
        shots=["Dein nächster Termin\nin der Taskleiste", "Eine Benachrichtigung\nvor dem Beginn", "Alle deine Kalender, dunkel oder hell"],
        demo=["Design-Review", "Wochenmeeting", "Produkt-Roadmap", "Zahnarzt", "1:1", "Yoga", "Arbeit", "Privat"],
    ),
    "fr": dict(
        short="Votre prochaine réunion Google Agenda dans la barre des tâches de Windows 11, à côté de la météo. Une notification s'affiche avant le début, avec un bouton pour rejoindre Google Meet, Zoom et Teams.",
        description="""Windows 11 n'affiche pas votre prochaine réunion Google Agenda dans la barre des tâches. Taskbar Calendar le fait : le titre et le compte à rebours s'affichent à gauche, à côté de la météo, et une notification apparaît à l'écran avant le début. Cliquez sur Rejoindre et vous êtes en ligne.

Conçu pour ceux qui utilisent Google Agenda sous Windows, avec un compte Gmail personnel ou Google Workspace au travail.

CE QUE FAIT L'APPLICATION
- Dans la barre des tâches : le titre, le compte à rebours (« dans 25 min ») et l'heure de début, toujours visibles à gauche, à côté de la météo.
- Avant la réunion : une petite notification avec le bouton Rejoindre, de 15 minutes avant jusqu'au début. Vous choisissez quand. Elle n'interrompt pas votre saisie et attend si une présentation ou une application est en plein écran.
- Un clic dans la barre des tâches : vos réunions des 14 prochains jours.
- Rejoignez Google Meet, Zoom, Microsoft Teams et Webex sans chercher le lien.

VOS AGENDAS
- Connecter Google : le navigateur s'ouvre, vous choisissez le compte et c'est fait. Accès en lecture seule.
- Ajoutez plusieurs agendas et comptes : travail, personnel, partagés. Activez ou désactivez chacun.
- Choisissez si la barre des tâches suit un seul agenda ou tous.
- Sans connexion ? Ajoutez un agenda avec son lien iCal privé. Les autres agendas proposant un lien iCal (ICS) https fonctionnent aussi.

LÉGÈRE ET PRIVÉE
- Moins de 1 Mo, sans service en arrière-plan.
- Sans publicité, sans télémétrie, sans abonnement. Vos agendas vont directement de leur fournisseur à votre PC.
- Les liens sont enregistrés chiffrés pour votre compte Windows.
- 10 langues, thème sombre et clair.
- Un petit prix unique, sans abonnement : un café pour le développeur. Open source (MIT).

AVERTISSEMENT DE GOOGLE À LA CONNEXION
Google n'a pas encore validé cette application et peut afficher un avertissement lorsque vous connectez votre compte. Pour continuer, choisissez Paramètres avancés puis Accéder à Taskbar Calendar. En cas de doute, consultez le code source sur GitHub avant de vous connecter. L'avertissement disparaîtra une fois l'application validée par Google, ce qui peut prendre de quelques semaines à plusieurs mois.

BON À SAVOIR
Nécessite Windows 11. La réunion s'affiche dans la barre des tâches de l'écran principal s'il y a de la place. Les événements d'une journée entière et les réunions refusées ne sont pas affichés. Les agendas sont actualisés toutes les 5 minutes ; Google peut mettre plus de temps à mettre à jour les liens après une modification.

Google Agenda, Google Meet, Google Workspace et Gmail sont des marques de Google LLC. Taskbar Calendar est une application indépendante, sans lien avec Google, Microsoft, Zoom ou Cisco.""",
        features=["Prochaine réunion et compte à rebours dans la barre des tâches de Windows 11", "Notification avant chaque réunion, au moment choisi", "Rejoignez Google Meet, Zoom, Teams et Webex en un clic", "Plusieurs comptes Google Agenda et liens iCal", "Liste des réunions des 14 prochains jours", "Thème sombre et clair, 10 langues", "Sans publicité ni télémétrie, open source"],
        keywords=["agenda barre des tâches", "rappel de réunion", "prochaine réunion", "widget agenda", "compte à rebours", "rejoindre réunion", "notifications"],
        shots=["Votre prochaine réunion\ndans la barre des tâches", "Une notification\navant le début", "Tous vos agendas, sombre ou clair"],
        demo=["Revue de design", "Point hebdo", "Feuille de route", "Dentiste", "1:1", "Yoga", "Travail", "Personnel"],
    ),
    "it": dict(
        short="La tua prossima riunione di Google Calendar sulla barra delle applicazioni di Windows 11, accanto al meteo. Una notifica compare prima dell'inizio, con il pulsante per partecipare su Google Meet, Zoom e Teams.",
        description="""Windows 11 non mostra la tua prossima riunione di Google Calendar sulla barra delle applicazioni. Taskbar Calendar sì: il titolo e il conto alla rovescia sono a sinistra, accanto al meteo, e una notifica compare sullo schermo prima dell'inizio. Fai clic su Partecipa e sei in chiamata.

Pensata per chi usa Google Calendar su Windows, con un account Gmail personale o con Google Workspace al lavoro.

COME TI AIUTA
- Sulla barra delle applicazioni: il titolo, il conto alla rovescia ("tra 25 min") e l'ora di inizio, sempre visibili a sinistra, accanto al meteo.
- Prima della riunione: una piccola notifica con il pulsante Partecipa, da 15 minuti prima fino all'inizio. Scegli tu quando. Non interrompe ciò che scrivi e aspetta se è aperta una presentazione o un'app a schermo intero.
- Un clic sulla barra: le tue riunioni dei prossimi 14 giorni.
- Partecipa a Google Meet, Zoom, Microsoft Teams e Webex senza cercare il link.

I TUOI CALENDARI
- Collega Google: si apre il browser, scegli l'account e hai finito. Accesso in sola lettura.
- Aggiungi più calendari e account: lavoro, personale, condivisi. Attiva o disattiva ciascuno.
- Scegli se la barra segue un calendario o tutti.
- Senza accesso? Aggiungi un calendario con il suo link iCal privato. Funzionano anche altri calendari con un link iCal (ICS) https.

LEGGERA E PRIVATA
- Meno di 1 MB, senza servizi in background.
- Niente pubblicità, telemetria o abbonamenti. I calendari arrivano direttamente dal fornitore al tuo PC.
- I link sono salvati cifrati per il tuo account Windows.
- 10 lingue, tema scuro e chiaro.
- Un piccolo prezzo unico, senza abbonamento: un caffè per lo sviluppatore. Open source (MIT).

AVVISO DI GOOGLE AL COLLEGAMENTO
Google non ha ancora verificato questa app, quindi può mostrare un avviso quando colleghi il tuo account. Per continuare, scegli Avanzate e poi Vai a Taskbar Calendar. In caso di dubbi, controlla il codice sorgente su GitHub prima di collegarti. L'avviso scomparirà quando Google avrà verificato l'app, cosa che può richiedere da alcune settimane a diversi mesi.

BUONO A SAPERSI
Richiede Windows 11. La riunione appare sulla barra del monitor principale quando c'è spazio. Gli eventi di un giorno intero e le riunioni rifiutate non vengono mostrati. I calendari si aggiornano ogni 5 minuti; Google può impiegare di più ad aggiornare i link dopo una modifica.

Google Calendar, Google Meet, Google Workspace e Gmail sono marchi di Google LLC. Taskbar Calendar è un'app indipendente, senza alcun legame con Google, Microsoft, Zoom o Cisco.""",
        features=["Prossima riunione e conto alla rovescia sulla barra di Windows 11", "Avviso prima di ogni riunione, quando vuoi tu", "Partecipa con un clic a Google Meet, Zoom, Teams e Webex", "Più account Google Calendar e link iCal", "Elenco delle riunioni dei prossimi 14 giorni", "Tema scuro e chiaro, 10 lingue", "Niente pubblicità né telemetria, open source"],
        keywords=["calendario barra applicazioni", "promemoria riunioni", "prossima riunione", "widget calendario", "conto alla rovescia", "partecipa riunione", "notifiche"],
        shots=["La prossima riunione,\nsulla barra", "Un avviso prima\ndell'inizio", "Tutti i tuoi calendari, scuro o chiaro"],
        demo=["Revisione design", "Riunione settimanale", "Roadmap prodotto", "Dentista", "1:1", "Yoga", "Lavoro", "Personale"],
    ),
    "ru": dict(
        short="Следующая встреча из Google Календаря на панели задач Windows 11, рядом с погодой. Перед началом появляется уведомление с кнопкой подключения к Google Meet, Zoom и Teams.",
        description="""Windows 11 не показывает следующую встречу из Google Календаря на панели задач. Taskbar Calendar показывает: название и обратный отсчёт видны слева, рядом с погодой, а перед началом появляется всплывающее уведомление. Нажмите «Подключиться», и вы на звонке.

Для тех, кто пользуется Google Календарём в Windows: с личным аккаунтом Gmail или с Google Workspace на работе.

ЧЕМ ПОМОГАЕТ
- На панели задач: название, обратный отсчёт («через 25 мин») и время начала всегда видны слева, рядом с погодой.
- Перед встречей: небольшое уведомление с кнопкой «Подключиться», от 15 минут до момента начала. Время выбираете вы. Оно не мешает печатать и ждёт, пока открыта презентация или полноэкранное приложение.
- Одно нажатие на панели задач: встречи на ближайшие 14 дней.
- Подключайтесь к Google Meet, Zoom, Microsoft Teams и Webex, не разыскивая ссылку.

ВАШИ КАЛЕНДАРИ
- Подключить Google: откроется браузер, выберите аккаунт, и всё готово. Доступ только для чтения.
- Несколько календарей и аккаунтов: рабочий, личный, общие. Каждый можно включить или выключить.
- Выберите, следить за одним календарём или за всеми.
- Без входа? Добавьте календарь по закрытой ссылке iCal. Подойдут и другие календари со ссылкой iCal (ICS) https.

ЛЁГКОЕ И ПРИВАТНОЕ
- Меньше 1 МБ, без фоновых служб.
- Без рекламы, телеметрии и подписки. Календари поступают напрямую от поставщика на ваш ПК.
- Ссылки хранятся в зашифрованном виде для вашей учётной записи Windows.
- 10 языков, тёмная и светлая тема.
- Небольшая разовая цена без подписки: кофе для разработчика. Открытый исходный код (MIT).

ПРЕДУПРЕЖДЕНИЕ GOOGLE ПРИ ПОДКЛЮЧЕНИИ
Google ещё не проверил это приложение, поэтому при подключении аккаунта может появиться предупреждение. Чтобы продолжить, выберите «Дополнительные настройки», затем «Перейти на страницу Taskbar Calendar». Если есть сомнения, перед подключением посмотрите исходный код на GitHub. Предупреждение исчезнет, когда Google проверит приложение; это может занять от нескольких недель до нескольких месяцев.

ПОЛЕЗНО ЗНАТЬ
Требуется Windows 11. Встреча видна на панели задач основного монитора, если там есть место. События на весь день и отклонённые встречи не показываются. Календари обновляются каждые 5 минут; Google может обновлять ссылки дольше.

Google Календарь, Google Meet, Google Workspace и Gmail являются товарными знаками Google LLC. Taskbar Calendar — независимое приложение, не связанное с Google, Microsoft, Zoom и Cisco.""",
        features=["Следующая встреча и обратный отсчёт на панели задач Windows 11", "Уведомление перед каждой встречей в выбранное время", "Подключение к Google Meet, Zoom, Teams и Webex одним нажатием", "Несколько аккаунтов Google Календаря и ссылки iCal", "Список встреч на ближайшие 14 дней", "Тёмная и светлая тема, 10 языков", "Без рекламы и телеметрии, открытый код"],
        keywords=["календарь панель задач", "напоминание о встрече", "следующая встреча", "виджет календаря", "обратный отсчёт", "уведомления календаря", "совещание"],
        shots=["Следующая встреча\nна панели задач", "Уведомление\nперед началом", "Все календари, тёмная или светлая тема"],
        demo=["Обзор дизайна", "Еженедельная встреча", "План продукта", "Стоматолог", "1:1", "Йога", "Работа", "Личный"],
    ),
    "ja": dict(
        short="Google カレンダーの次の会議を Windows 11 のタスクバー、天気の隣に表示。開始前にトースト通知が表示され、Google Meet、Zoom、Teams にワンクリックで参加できます。",
        description="""Windows 11 のタスクバーには、Google カレンダーの次の会議は表示されません。Taskbar Calendar なら、会議名とカウントダウンを左側の天気の隣に表示し、開始前にトースト通知でお知らせします。「参加」をクリックすれば、すぐに通話に入れます。

Windows で Google カレンダーを使う方のためのアプリです。個人の Gmail アカウントでも、職場の Google Workspace でも使えます。

できること
- タスクバー: 会議名、残り時間（「25分後」）、開始時刻を左側の天気の隣に常に表示します。
- 会議の前: 「参加」ボタン付きの小さな通知を表示します。15 分前から開始時刻まで、タイミングを選べます。入力の邪魔をせず、プレゼンテーションや全画面アプリの使用中は待機します。
- タスクバーをクリック: 今後 14 日間の会議を一覧表示します。
- Google Meet、Zoom、Microsoft Teams、Webex に、リンクを探さずに参加できます。

カレンダー
- Google を接続: ブラウザーが開くので、アカウントを選ぶだけで完了です。アクセスは読み取り専用です。
- 仕事、個人、共有など、複数のカレンダーとアカウントを追加し、個別にオン・オフできます。
- タスクバーに表示するカレンダーを 1 つにするか、すべてにするかを選べます。
- サインインしない場合は、非公開の iCal リンクでカレンダーを追加できます。https の iCal（ICS）リンクがある、ほかのカレンダーも使えます。

軽量でプライベート
- 1 MB 未満。バックグラウンド サービスはありません。
- 広告、テレメトリ、サブスクリプションはありません。カレンダーは提供元から直接 PC に届きます。
- リンクは Windows アカウント用に暗号化して保存します。
- 10 言語、ダークとライトのテーマ。
- サブスクリプションなしの少額の買い切りです。開発者へのコーヒー 1 杯分の応援になります。オープンソース（MIT）。

接続時の Google の警告について
このアプリは Google の確認がまだ完了していないため、アカウントの接続時に警告が表示されることがあります。続けるには「詳細」を選び、「Taskbar Calendar に移動」を選んでください。不安な場合は、接続する前に GitHub でソース コードをご確認ください。警告は Google の確認が完了すると表示されなくなります。確認には数週間から数か月かかることがあります。

ご確認ください
Windows 11 が必要です。会議は、空きスペースがある場合にメイン モニターのタスクバーに表示されます。終日の予定と辞退した会議は表示しません。カレンダーは 5 分ごとに更新します。変更後、Google 側のリンクの更新に時間がかかることがあります。

Google カレンダー、Google Meet、Google Workspace、Gmail は Google LLC の商標です。Taskbar Calendar は独立したアプリで、Google、Microsoft、Zoom、Cisco とは関係ありません。""",
        features=["次の会議とカウントダウンを Windows 11 のタスクバーに表示", "会議の前に、選んだタイミングで通知", "Google Meet、Zoom、Teams、Webex にワンクリックで参加", "複数の Google カレンダー アカウントと iCal リンク", "今後 14 日間の会議一覧", "ダークとライトのテーマ、10 言語", "広告とテレメトリなし、オープンソース"],
        keywords=["タスクバー カレンダー", "会議 通知", "次の会議", "カレンダー ウィジェット", "会議 リマインダー", "カウントダウン", "予定 通知"],
        shots=["次の会議を\nタスクバーに", "始まる前に\nお知らせ", "すべてのカレンダーを、ダークでもライトでも"],
        demo=["デザインレビュー", "週次ミーティング", "製品ロードマップ", "歯医者", "1on1", "ヨガ", "仕事", "個人"],
    ),
    "ko": dict(
        short="Google 캘린더의 다음 회의를 Windows 11 작업 표시줄의 날씨 옆에 표시합니다. 시작 전에 알림이 나타나며 Google Meet, Zoom, Teams에 클릭 한 번으로 참가할 수 있습니다.",
        description="""Windows 11 작업 표시줄에는 Google 캘린더의 다음 회의가 표시되지 않습니다. Taskbar Calendar는 제목과 카운트다운을 왼쪽 날씨 옆에 보여 주고, 시작 전에 토스트 알림을 띄웁니다. '참가'를 클릭하면 바로 통화에 들어갑니다.

Windows에서 Google 캘린더를 쓰는 분을 위한 앱입니다. 개인 Gmail 계정과 직장의 Google Workspace 모두 사용할 수 있습니다.

주요 기능
- 작업 표시줄: 왼쪽 날씨 옆에 제목, 남은 시간('25분 후'), 시작 시간이 항상 표시됩니다.
- 회의 전: '참가' 버튼이 있는 작은 알림이 나타납니다. 15분 전부터 시작 시점까지 원하는 때를 고를 수 있습니다. 입력을 방해하지 않으며, 프레젠테이션이나 전체 화면 앱을 사용하는 동안에는 기다립니다.
- 작업 표시줄 클릭: 앞으로 14일간의 회의 목록을 봅니다.
- 링크를 찾지 않고 Google Meet, Zoom, Microsoft Teams, Webex에 참가하세요.

캘린더
- Google 연결: 브라우저가 열리면 계정을 선택하기만 하면 됩니다. 읽기 전용 액세스입니다.
- 업무, 개인, 공유 등 여러 캘린더와 계정을 추가하고 각각 켜거나 끌 수 있습니다.
- 작업 표시줄에 한 캘린더만 표시할지 모두 표시할지 선택하세요.
- 로그인하지 않으려면 비공개 iCal 링크로 캘린더를 추가하세요. https iCal(ICS) 링크를 제공하는 다른 캘린더도 사용할 수 있습니다.

가볍고 안전하게
- 1MB 미만이며 백그라운드 서비스가 없습니다.
- 광고, 원격 분석, 구독이 없습니다. 캘린더는 제공업체에서 PC로 바로 전달됩니다.
- 링크는 Windows 계정용으로 암호화되어 저장됩니다.
- 10개 언어, 다크 및 라이트 테마.
- 구독 없이 한 번만 내는 작은 금액으로, 개발자에게 커피 한 잔이 됩니다. 오픈 소스(MIT).

연결할 때 표시되는 Google 경고
Google이 아직 이 앱을 확인하지 않아 계정을 연결할 때 경고가 표시될 수 있습니다. 계속하려면 '고급'을 선택한 다음 'Taskbar Calendar(으)로 이동'을 선택하세요. 궁금한 점이 있으면 연결하기 전에 GitHub에서 소스 코드를 확인하세요. Google이 앱을 확인하면 경고가 사라지며, 몇 주에서 몇 달이 걸릴 수 있습니다.

참고 사항
Windows 11이 필요합니다. 공간이 있을 때 주 모니터의 작업 표시줄에 회의가 표시됩니다. 종일 일정과 거절한 회의는 표시되지 않습니다. 캘린더는 5분마다 새로 고쳐지며, 변경 후 Google의 링크 업데이트는 더 오래 걸릴 수 있습니다.

Google 캘린더, Google Meet, Google Workspace, Gmail은 Google LLC의 상표입니다. Taskbar Calendar는 독립적인 앱이며 Google, Microsoft, Zoom, Cisco와 관련이 없습니다.""",
        features=["Windows 11 작업 표시줄에 다음 회의와 카운트다운 표시", "원하는 시점에 회의 전 알림", "Google Meet, Zoom, Teams, Webex에 클릭 한 번으로 참가", "여러 Google 캘린더 계정과 iCal 링크", "앞으로 14일간의 회의 목록", "다크 및 라이트 테마, 10개 언어", "광고와 원격 분석 없음, 오픈 소스"],
        keywords=["작업 표시줄 캘린더", "회의 알림", "다음 회의", "캘린더 위젯", "회의 카운트다운", "회의 참가", "일정 알림"],
        shots=["다음 회의를\n작업 표시줄에서", "시작하기 전에\n알림", "모든 캘린더를 다크 또는 라이트로"],
        demo=["디자인 리뷰", "주간 회의", "제품 로드맵", "치과", "1:1", "요가", "업무", "개인"],
    ),
    "zh-Hans": dict(
        short="在 Windows 11 任务栏的天气旁显示 Google 日历的下一个会议。开始前弹出通知，一键加入 Google Meet、Zoom 和 Teams。",
        description="""Windows 11 任务栏不会显示 Google 日历中的下一个会议，Taskbar Calendar 可以：会议名称和倒计时显示在左侧天气旁，开始前还会弹出通知。点击“加入”即可进入通话。

适合在 Windows 上使用 Google 日历的用户，个人 Gmail 帐号和公司的 Google Workspace 均可使用。

它能做什么
- 任务栏：在左侧天气旁始终显示会议名称、倒计时（“25分钟后”）和开始时间。
- 会议前：显示带“加入”按钮的小通知，可选择从提前 15 分钟到开始时提醒。它不会打断你的输入，在演示或全屏应用运行时会等待。
- 点击任务栏：查看未来 14 天的会议。
- 无需查找链接即可加入 Google Meet、Zoom、Microsoft Teams 和 Webex。

你的日历
- 连接 Google：浏览器打开后选择帐号即可。仅只读访问。
- 可添加多个日历和帐号：工作、个人、共享，并可分别开启或关闭。
- 选择任务栏显示一个日历还是全部日历。
- 不想登录？可使用私密 iCal 链接添加日历。提供 https iCal (ICS) 链接的其他日历也可使用。

轻巧且私密
- 不到 1 MB，没有后台服务。
- 无广告、无遥测、无订阅。日历直接从提供方传到你的电脑。
- 链接针对你的 Windows 帐户加密保存。
- 10 种语言，深色和浅色主题。
- 价格很低，一次购买，无需订阅：请开发者喝杯咖啡。开源 (MIT)。

连接时的 GOOGLE 警告
Google 尚未验证此应用，因此连接帐号时可能会显示警告。如要继续，请选择“高级”，然后选择“转至 Taskbar Calendar”。如有疑问，请在连接前到 GitHub 查看源代码。Google 完成验证后，警告就会消失，这可能需要几周到几个月。

须知
需要 Windows 11。主显示器的任务栏有空间时会显示会议。全天活动和你已拒绝的会议不会显示。日历每 5 分钟刷新一次；更改后，Google 更新日历链接可能需要更长时间。

Google 日历、Google Meet、Google Workspace 和 Gmail 是 Google LLC 的商标。Taskbar Calendar 是独立应用，与 Google、Microsoft、Zoom 或 Cisco 无关。""",
        features=["在 Windows 11 任务栏显示下一个会议和倒计时", "在你选择的时间发出会议通知", "一键加入 Google Meet、Zoom、Teams 和 Webex", "多个 Google 日历帐号和 iCal 链接", "未来 14 天的会议列表", "深色和浅色主题，10 种语言", "无广告、无遥测、开源"],
        keywords=["任务栏日历", "会议提醒", "下一个会议", "日历小组件", "会议倒计时", "加入会议", "日程通知"],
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
