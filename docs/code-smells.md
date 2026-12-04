# Code smells i ReceiptHelper

## Före

1. Code smell: Otydliga namn (enbokstavsnamn)
Var: rad 7 (parametrarna n, s, b, t, e, x) och rad 9, 26, 31, 38 och 55 (lokala variabler r, m, p, d, f)
Åtgärd: Byta namn till till exempel customerName, seconds, bikeId, customerType, email, sendEmail, receipt, startedMinutes, price, discount och amountToPay, med editorns Rename.

2. Code smell: Magiska tal
Var: rad 26 och 27 (60), rad 31 (10 och 2.5m), rad 32 och 34 (250), rad 39 till 49 (1, 2, 3 samt 0.1m, 0.2m och 0.5m)
Åtgärd: Ersätta talen med namngivna konstanter, till exempel SecondsPerMinute, StudentDiscountRate, PensionerDiscountRate och StaffDiscountRate.

3. Code smell: Lång metod
Var: rad 7 till 69, metoden Make är över 60 rader och gör allt: hälsning, tid, pris, rabatt, belopp och e-post
Åtgärd: Extrahera små privata metoder för hälsning, påbörjade minuter, rabatt, e-postraden och formatering av belopp.

4. Code smell: Duplicerad kod, prisberäkningen
Var: rad 26 till 35, samma beräkning som redan finns i PriceCalculator
Åtgärd: Anropa PriceCalculator.Calculate(seconds) i stället, så att prisregeln bara finns på ett ställe.

5. Code smell: Duplicerad kod, formatering av belopp
Var: rad 37, 53 och 56, samma ToString("0.00", ...).Replace('.', ',') tre gånger
Åtgärd: Extrahera en metod FormatAmount som alla tre raderna anropar.

6. Code smell: Kundtyp som heltal (primitive obsession)
Var: rad 7 (int t) och rad 39 till 49 (t == 1, t == 2, t == 3)
Åtgärd: Ersätta heltalet med en enum CustomerType med värdena Regular, Student, Pensioner och Staff.

7. Code smell: För många parametrar
Var: rad 7, metoden tar sex parametrar
Åtgärd: Samla parametrarna i en record och byta namn till ReceiptBuilder.Build (valfritt steg 8).

8. Code smell: Flaggargument
Var: rad 7 (bool x) och rad 57, en boolesk parameter styr om e-postraden ska skrivas
Åtgärd: Ge parametern ett beskrivande namn, sendEmail, och lägga e-postraden i en egen metod.

9. Code smell: Djupt nästlade villkor och duplicerad hälsning
Var: rad 10 till 24, "Hej!\n" skrivs på två ställen i nästlade if-satser
Åtgärd: Förenkla med string.IsNullOrEmpty i en metod Greeting.

10. Code smell: Svag e-postkontroll som dubblerar EmailValidator
Var: rad 59, e.Contains("@") godkänner till exempel "anna@"
Åtgärd: Notera skillnaden mot EmailValidator och ta beslut om den ska användas här.

## Efter

Vad blev bättre:
Alla variabler och parametrar har namn som säger vad de innehåller, rabattsatserna och sekunder per minut är konstanter, och kundtypen är en enum i stället för ett heltal. Metoden Make har krympt från drygt 60 till cirka 20 rader genom att hälsning, påbörjade minuter, rabatt, e-postrad och formatering av belopp ligger i egna metoder. Prisberäkningen är borttagen och ReceiptHelper anropar PriceCalculator, så prisregeln P1 till P3 finns bara på ett ställe. Alla tolv characterization tests var gröna efter varje steg, vilket visar att beteendet inte har ändrats.

Vad återstår:
Make tar fortfarande sex parametrar, vilket gör anropen svåra att läsa och lätta att blanda ihop, till exempel seconds och bikeId som båda är heltal. Det kan lösas med en record och ett byte till ReceiptBuilder.Build (steg 8). Texten byggs också fortfarande med upprepade strängsammanfogningar, där en StringBuilder hade varit tydligare.

En sak jag medvetet lät vara, och varför:
E-postkontrollen e.Contains("@") är kvar, trots att den godkänner till exempel "anna@" som EmailValidator avvisar. Att byta till EmailValidator skulle ändra vad kunden faktiskt får, och refaktorering ska inte ändra beteende. Det behöver beslutas som ett eget krav i US4 och testas med ett nytt testfall, inte smygas in under en refaktorering.