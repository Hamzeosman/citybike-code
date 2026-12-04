# Acceptanstest för CityBike

## US1 Registrera konto

Scenario: Myndig kund med giltig e-post registrerar sig
 Given dagens datum är 19 mars 2026
 And Anna är född 19 mars 2008 och anger e-postadressen anna@stad.se
 When Anna skickar registreringsformuläret
 Then visas meddelandet "Ditt konto är skapat"
 And Anna kan logga in med anna@stad.se
Spårbarhet: US1, T9, AgeValidator, EmailValidator
Nivå om det automatiseras: systemtest

Scenario: Kund som fyller 18 i morgon nekas
 Given dagens datum är 19 mars 2026
 And Bo är född 20 mars 2008 och anger e-postadressen bo@stad.se
 When Bo skickar registreringsformuläret
 Then visas meddelandet "Du måste vara minst 18 år"
 And inget konto skapas för bo@stad.se
Spårbarhet: US1, T9, AgeValidator
Nivå om det automatiseras: enhetstest

## US2 Boka och låsa upp

Scenario: Boka en ledig cykel med fullt batteri
 Given cykel 1 har status Available och 82 procent batteri
 When kunden bokar cykel 1
 Then visas cykel 1 som upplåst i appen
 And upplåsningskommandot har skickats exakt en gång
Spårbarhet: US2, B1
Nivå om det automatiseras: systemtest

Scenario: Boka en cykel med för lågt batteri
 Given cykel 3 har status Available och 9 procent batteri
 When kunden försöker boka cykel 3
 Then visas meddelandet "Batteriet är för lågt, välj en annan cykel"
 And ingen upplåsning skickas
Spårbarhet: US2, B4
Nivå om det automatiseras: enhetstest

## US3 Se priset

Scenario: Resa på 61 sekunder kostar två påbörjade minuter
 Given kunden har låst upp en cykel
 When kunden lämnar tillbaka cykeln efter 61 sekunder
 Then visas priset 15 kr
Spårbarhet: US3, P1, P2
Nivå om det automatiseras: integrationstest

Scenario: Resa med negativ tid nekas
 Given en resa där sluttiden har registrerats 5 sekunder före starttiden
 When priset hämtas för resan
 Then svarar systemet med ett felmeddelande om ogiltig tid
 And inget pris visas för kunden
Spårbarhet: US3, P2
Nivå om det automatiseras: integrationstest

## US4 Få kvitto

Scenario: Student får tio procent rabatt på kvittot
 Given Anna är registrerad som student med e-postadressen anna@example.com
 When Anna avslutar en resa på 18 minuter med cykel 7
 Then visar kvittot "Pris före rabatt: 55,00 kr"
 And kvittot visar "Rabatt: 5,50 kr" och "Att betala: 49,50 kr"
 And kvittot skickas till anna@example.com
Spårbarhet: US4, P1, P2
Nivå om det automatiseras: enhetstest

Scenario: Kvitto skickas inte till ogiltig e-postadress
 Given Anna har angett e-postadressen anna.example.com
 When Anna avslutar en resa på 18 minuter med cykel 7
 Then visar kvittot "Ingen giltig e-postadress, kvittot skickas inte"
 And inget e-postmeddelande skickas
Spårbarhet: US4
Nivå om det automatiseras: enhetstest

Scenario: Ekonomiansvarig godkänner kvittots innehåll
 Given ett kvitto för en pensionär och en resa på 18 minuter har skapats i testmiljön
 When ekonomiansvarig läser kvittot
 Then visar kvittot pris före rabatt 55,00 kr, rabatt 11,00 kr och att betala 44,00 kr
 And ekonomiansvarig skriver under att kvittot stämmer med P1 till P3
Spårbarhet: US4, T10, P1 till P3
Nivå om det automatiseras: manuellt acceptanstest

## US5 Underhåll av cykel

Scenario: Cykel under underhåll går inte att boka
 Given cykel 5 har status Maintenance och 90 procent batteri
 When kunden försöker boka cykel 5
 Then visas meddelandet "Cykeln är inte ledig"
 And ingen upplåsning skickas
Spårbarhet: US5, B3
Nivå om det automatiseras: enhetstest

Scenario: Tekniker gör en cykel bokningsbar igen
 Given teknikern Erik är inloggad i adminpanelen på sin surfplatta
 And cykel 5 har status Maintenance
 When Erik ändrar status för cykel 5 till Available
 Then visas cykel 5 som ledig på kundappens karta inom 10 sekunder
Spårbarhet: US5, K7
Nivå om det automatiseras: manuellt acceptanstest

## US6 Skydd av kunduppgifter

Scenario: Hämta kundlistan utan nyckel
 Given API:et är igång
 When någon anropar GET /api/admin/customers utan huvudet X-Api-Key
 Then blir svaret 401 Unauthorized
 And inga kundnamn skickas i svaret
Spårbarhet: US6, T11, G3, R4
Nivå om det automatiseras: integrationstest

Scenario: Hämta kundlistan med giltig nyckel
 Given API:et är igång
 When administratören anropar GET /api/admin/customers med huvudet X-Api-Key: test-admin-key
 Then blir svaret 200 OK
 And svaret innehåller "Anna Svensson" och "Bo Karlsson"
Spårbarhet: US6, T11
Nivå om det automatiseras: integrationstest

## Reflektion

Scenarierna där ekonomiansvarig granskar kvittot (US4) och där teknikern ändrar status på surfplattan (US5) måste köras manuellt, eftersom det är en människa som avgör om innehållet stämmer och om gränssnittet fungerar i fält, och det kan inte ett automatiskt test bedöma.