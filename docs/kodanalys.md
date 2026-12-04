# Kodanalys av CityBike.Core

## Före
Antal varningar: 18 unika varningar (36 rader i analys-fore.txt, eftersom bygget skriver varje varning två gånger), varav 10 i TripLogger.cs. Regler: CA1822 (5), CA1307 (4), CA1305 (2), CA1062 (1), CA1031 (1), CS0219 (1), CS8602 (1), CA1051 (1), CA1847 (1), CA2201 (1).

## Prioritering

Regel-id: CS8602
Var: TripLogger.cs rad 10, customerName.Trim()
Vad det betyder: Möjlig null-referens. Parametern får vara null, men metoden anropar Trim() utan att kontrollera det.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Om ett kundnamn saknas kraschar metoden med NullReferenceException. Det kan hända på riktigt, eftersom namnet är valfritt i ReceiptHelper. Samma rad ger också CA1062, som försvinner med samma åtgärd.

Regel-id: CA1031
Var: TripLogger.cs rad 21, catch (Exception) i ParseSeconds
Vad det betyder: Metoden fångar alla typer av undantag, även sådana som inte har med tolkningen att göra.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Att fånga allt döljer riktiga fel och gör dem svåra att hitta. int.TryParse löser uppgiften utan undantag alls.

Regel-id: CA1305
Var: TripLogger.cs rad 11 (string.Format) och rad 19 (int.Parse)
Vad det betyder: Formatering och tolkning beror på datorns språkinställningar.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Samma kod kan ge olika resultat på en utvecklares svenska dator och på servern. Det kan bryta både loggar och tolkning av tal, och det syns inte i testerna förrän det körs i en annan miljö.

Regel-id: CA2201
Var: TripLogger.cs rad 29, throw new Exception(...)
Vad det betyder: Metoden kastar den mest allmänna undantagstypen.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Den som anropar kan inte fånga just det här felet utan att fånga alla fel. En specifik typ, InvalidOperationException, gör felet hanterbart.

Regel-id: CA1051
Var: TripLogger.cs rad 5, public string LastMessage
Vad det betyder: Ett publikt fält som vem som helst kan skriva över utifrån.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Klassen kan inte skydda sitt eget tillstånd. En egenskap med private set gör att bara klassen själv kan ändra värdet.

Regel-id: CS0219
Var: TripLogger.cs rad 9, int unused = 5
Vad det betyder: En variabel som tilldelas men aldrig används.
Beslut (åtgärda, planera eller undertrycka): åtgärda
Skäl: Bryter inget, men är död kod som förvirrar läsaren och skapar brus bland varningarna. Det tar några sekunder att ta bort.

Regel-id: CA1822
Var: TripLogger.cs rad 15 och 27, samt PriceCalculator.Calculate, AgeValidator.IsAdult och EmailValidator.IsValid
Vad det betyder: Metoden använder ingen instansdata och kan göras statisk.
Beslut (åtgärda, planera eller undertrycka): undertrycka (sänkt till suggestion i .editorconfig)
Skäl: Det är en stilfråga och inget fel. Att göra metoderna statiska skulle kräva att alla tester och API:ets beroendeinjektion av PriceCalculator ändras, för en mycket liten vinst.

Regel-id: CA1307
Var: EmailValidator (Contains och IndexOf, 3 ställen) och ReceiptHelper.EmailLine (Contains)
Vad det betyder: Strängjämförelser utan att ange StringComparison.
Beslut (åtgärda, planera eller undertrycka): planera
Skäl: Jämförelserna gäller enskilda tecken som @ och punkt, så resultatet påverkas inte av språkinställningen i praktiken. Det gör koden tydligare och bör göras, men det är inte akut.

Regel-id: CA1847
Var: ReceiptHelper.EmailLine, email.Contains("@")
Vad det betyder: En sträng med ett tecken används där en char-överlagring finns.
Beslut (åtgärda, planera eller undertrycka): planera
Skäl: Ger bara en liten prestandavinst. Det tas lämpligast tillsammans med beslutet om e-postkontrollen, som medvetet lämnades orörd i lektion 5.

De tre viktigaste, som vi kom överens om i paret: CS8602, CA1031 och CA1305, eftersom de kan ge krascher, dolda fel eller olika beteende i olika miljöer.

## Efter
Antal varningar: 5 unika varningar (från 18), varav 0 i TripLogger.cs. Kvar finns CA1307 (4) i EmailValidator och ReceiptHelper och CA1847 (1) i ReceiptHelper, som vi valde att planera. I TripLogger åtgärdades CS0219, CA1051, CA2201, CA1031, CA1305 och CS8602 i var sin commit, och CA1062 försvann med åtgärden för CS8602. CA1822 sänktes till suggestion i .editorconfig, eftersom det är en stilfråga och en ändring till static skulle kräva att alla tester och API:ets beroendeinjektion av PriceCalculator skrivs om. Beteendet ändrades för Describe, som nu skriver okänd kund i stället för att krascha när namnet saknas, och för Fail, som kastar InvalidOperationException. Båda ändringarna visas av tester i TripLoggerTests.

## Kodtäckning
Före: 90,7 procent line coverage (108 av 119 rader) och 95,6 procent branch coverage (44 av 46) för CityBike.Core. Lägst täckning hade TripLogger (61,5 procent), där ParseSeconds saknade tester helt, och PriceCalculator (72,7 procent).
Efter: 94,9 procent line coverage (113 av 119 rader) och 100 procent branch coverage (46 av 46) för CityBike.Core. TripLogger har 100 procent efter tester för ParseSeconds med giltiga tal, tom text, bokstäver och ett decimaltal med komma. PriceCalculator ligger kvar på 72,7 procent och ReceiptHelper på 94,4 procent, eftersom de sex rader som saknas är decimal-konstanter som sätts i en statisk konstruktor som aldrig körs. Metoderna i båda klasserna har full täckning av både rader och grenar, så de saknade raderna kan inte täckas av något meningsfullt test.

## Reflektion
Den viktigaste varningen var CS8602, eftersom den pekade på en riktig krasch: Describe kraschade med NullReferenceException när ett kundnamn saknades, något som kan hända i drift. CA1031 och CA1305 var också värdefulla, eftersom de visade fel som inte syns i testerna men kan ge dolda fel eller olika resultat på olika datorer. Minst användbar var CA1822, som föreslog att göra metoder statiska. Det är en stilfråga utan risk, och att följa den hade krävt att tester och beroendeinjektion skrivs om. Täckningssiffran visade var tester saknades helt, som ParseSeconds, men den sa ingenting om testernas kvalitet. PriceCalculator visar 72,7 procent fast metoden är fullt testad, och ett test utan Assert skulle ge lika hög täckning som ett bra test. Jag skulle vilja att analysen körs vid varje bygge lokalt och automatiskt vid varje pull request, så att nya varningar syns innan koden granskas och slås ihop.