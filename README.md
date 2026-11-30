# KKV2
for testing

## API testimine Swaggeriga

1. Ava lahendus Visual Studios ja kontrolli, et `appsettings.json` failis olev andmebaasi ühendus töötab.
2. Uuenda andmebaas (Package Manager Console):
   ```
   Update-Database -Project KeelteKoolV2.Data -StartupProject KeelteKoolV2
   ```
   või käsurealt (lahenduse kaustas):
   ```
   dotnet tool install --global dotnet-ef
   dotnet ef database update --project KeelteKoolV2.Data --startup-project KeelteKoolV2
   ```
3. Käivita projekt `KeelteKoolV2` (profiil `https`).
4. Ava brauseris `https://localhost:8000/docs`

Swagger töötab ainult Development keskkonnas.

### Endpointid

Igal kontrolleril on 5 meetodit:

| Meetod | Aadress | Mida teeb |
|---|---|---|
| GET | `/api/students` | kõik õpilased |
| GET | `/api/students/{id}` | üks õpilane |
| POST | `/api/students` | lisab õpilase |
| PUT | `/api/students/{id}` | muudab õpilast |
| DELETE | `/api/students/{id}` | kustutab õpilase |

Samamoodi töötavad `/api/lecturers` (õpetajad) ja `/api/languagecourses` (keelekursused).

### Vastuse koodid

- `200` / `201` / `204` - päring õnnestus
- `400` - valed andmed (nt puudub kohustuslik väli või id ei ole õiges formaadis)
- `404` - sellise id-ga kirjet ei ole
