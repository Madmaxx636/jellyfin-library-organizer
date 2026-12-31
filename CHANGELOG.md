# Changelog

## 1.1.3 - Collections stay put alongside TMDb Box Sets

Fixed
- **Collections such as "The 1990s" were deleted at every library scan and made again afterwards** on servers that also have the TMDb Box Sets plugin. Jellyfin looked the name up on TMDb and gave the collection the id of an unrelated one; TMDb Box Sets then removed it because none of your movies belong to that. Collections this plugin makes are now locked against online lookups, and wrong ids are taken off existing ones at the next sync. A collection whose titles really are in that TMDb collection keeps its id.

Notes
- You can still edit a locked collection by hand. If you unlock one, the next sync locks it again.

## 1.1.2 - Warns when collections crowd out movies

New
- **A warning when Jellyfin's "Group movies into collections" is on**, with a button to turn it off. That setting shows a collection in place of every movie that is in one. Because this plugin puts nearly every movie in a genre or country collection, "Recently added" and movie lists in every app (web, Jellyflix, media centres) filled with collections. Turning it off shows the movies again; the collections stay on the Collections page.

## 1.1.1 - Collections in A to Z order, and title words learn too

Changed
- **The Collections page is plain A to Z.** Christmas Movies sits under C and Filipino Movies under F, with franchises, countries and genres mixed in by name. Pins, groups and "put these collections first" are ignored while this is on. This is switched on once for existing installs; turn off "Sort every collection A to Z" on the Automatic tab to get pins and groups back.
- "Never in this collection", "Always in this collection" and the public lists on each collection are shown and saved in A to Z order, with numbers in order (High School Musical, 2, 3).

Fixed
- A title word on a rule (for example "musical" on the Christmas rule) was always trusted, so High School Musical and every other title with that word still got in, and the online Wikidata check skipped them. Title words are now learned like tags and genres: a word that rarely matches the public list, or that you removed three or more titles for, stops counting. The word that names the list itself ("christmas" for "Christmas film") is never ignored. Undo it on the Overview tab.

## 1.1.0 - More story orders, and Christmas that stays Christmas

New
- **Story order for 19 more franchises:** Marvel Cinematic Universe, X-Men, Fast and Furious (Tokyo Drift in its place), Planet of the Apes, Alien, Middle-earth (Hobbit first), Mad Max, Predator, The Conjuring films, Transformers, Despicable Me, The Hunger Games, Insidious, The Purge, Monsters Inc., Kingsman, The Omen, Underworld and Hannibal Lecter. They are matched by title and year, so they work with any metadata provider. Star Wars and Indiana Jones are unchanged.
- **Automatic franchise collections now default to story order**, falling back to release order for franchises without a built-in one. Your existing setting is switched once from Release to Story; change it under Automatic if you prefer release order.
- **Learns which tags and genres to trust.** On a rule that uses a public list (the Christmas rule), a tag or genre that almost never shows up on that list, like "Musical", stops counting for that rule. Words the rule also searches titles for (like "christmas") are never ignored, and a tag you removed three or more titles for counts against itself.
- **Checks unsure titles on Wikidata.** A title matched by only one weak signal is looked up by its IMDb id. If Wikidata knows the film, lists genres for it and none is the one the rule wants, it is left out. A title with the word in its name, or one you included yourself, is never left out this way. Answers are remembered for 90 days.
- **Preview shows how sure each match is:** Confirmed (on the public list or included by you), Likely (two kinds of signal agree) or Unsure (one weak signal).
- **"What the plugin learned" on the Overview tab** lists ignored tags and genres and titles ruled out online, each with a button to undo it ("Use it anyway", "Keep it").
- Two new switches in Settings turn the learning and the online check off.

Notes
- The online check sends the IMDb ids of the few unsure titles to Wikidata (nothing else). Turn it off in Settings, or turn off the public database, to stay fully offline.
- The settings page has a new address (page version 7).

## 1.0.1 - Same release, new version number

Changed
- Nothing in the plugin itself changed from the rebuilt 1.0.0. This release only gives that build its own version number, so Jellyfin offers it as an update and the checksum matches. If you installed 1.0.0 before 15 November 2026 and the catalog shows a checksum error or no update, install 1.0.1.

## 1.0.0 - First stable release

New
- **Sort anything every way.** Each collection can be ordered by release date, year, name, rating, runtime, date added, or story order, ascending or descending. Titles with no value (no rating, no date) always go last. The preview shows the exact order.
- **Story order.** Built in for Star Wars (prequels, Clone Wars, Solo, Rogue One, original trilogy, sequels) and Indiana Jones (Temple of Doom first). For any other franchise, choose Story order on your own collection and move titles with the arrows; your order is saved with the collection.
- **Order the collections themselves.** Pin one near the top, or order automatic collections A-Z, newest releases first, oldest first, highest rated or biggest first. Franchises, countries and genres can stay in their own groups.
- **Order for franchises, countries and genres** is set once under Automatic (franchises default to release order).
- **Home rows follow the collection's order** by default, or use their own. A row can hide titles you have already watched.
- **Preview what the next sync would change** (what would be created, added, removed or skipped) without changing anything.
- **Last sync report** on the Overview tab: when it ran, what it created and updated.
- **Backup:** download your collections and settings as a file, or load them back (for example on a new server). Loading only fills the page until you press Save.
- **Quality of life:** search your collections, duplicate and turn them on or off, a live title count on every collection, a warning when a collection has too few titles, "Unsaved changes" indicator, Ctrl+S to save, and "Save and sync now" that tells you when it finished.

Changed
- **A new, simpler settings page** with four tabs: Collections, Automatic, Overview, Settings. Collections are cards you open to edit; rarely used filters sit under "More filters". Everything from before is still there.
- Automatic collections no longer use numbered sort positions that grew with the library; they use three fixed groups, so the order stays the same as titles are added.
- Settings the sync owns (the list of automatic collections and what it created) can no longer be overwritten by a settings page that was loaded before a sync.
- The settings page has a new address (page version 6). The server keeps your newer settings if an older cached page saves.

Notes
- Jellyfin can only sort a collection page itself by a few keys, ascending. For everything else (story order, rating, newest first) the plugin stores the collection in the order you chose and keeps it that way on every sync.
- Franchises come from the collection TMDb gives each movie. Collections are listed under their first letter on the Collections page, so use the sort button or the A-Z bar to find them, or turn on "Show on home".
- Includes everything from 0.1 to 0.7: rules, genres, countries you choose, franchises, the public Christmas list with corrections, generated artwork, automatic sync, and home screen rows.

## 0.7.0 - Franchises, and only the countries you choose

New
- **Franchise collections.** Movies from the same franchise (Star Wars, Indiana Jones, The Lord of the Rings...) are grouped automatically, using the collection TMDb gives each movie. Names drop the word "Collection" ("Star Wars Collection" becomes "Star Wars"), movies are in release order, and a franchise needs at least 2 movies (you can raise that). Turn it off in settings.
- **Franchises field on rules**, so you can also build your own rule from a TMDb collection name, and a "Franchises" list in the "What is in my library" panel.
- **Artwork for all of these** as for every collection: the first film of a franchise leads its cover.

Changed
- **Countries are no longer grouped automatically. Only the countries you list in settings get a collection**, named with the adjective: Philippines gives "Filipino Movies", United Kingdom gives "British Movies", Japan gives "Japanese Movies" and so on (others become "Movies from Peru"). The list starts with Philippines and United Kingdom; edit it in Settings, "Automatic collections". USA, United States and United States of America count as the same country, as do the other common spellings.
- **One-time cleanup:** the old "Movies from X" collections that earlier versions made for every country are removed on the first sync after updating, unless you list that country. Only collections the plugin made are removed; your media is never touched.
- A franchise Jellyfin already made itself (its built-in "automatically add to collection" option) is skipped so you don't get two.
- The settings page has a new address (page version 4).

## 0.6.0 - Artwork for every collection

- **Posters, thumbs and backdrops for all your collections**, made automatically. The default is a mosaic of the posters of the titles inside, with the collection name, a title count and an accent colour picked from the name. The thumb and backdrop (used by home screen rows and the collection page) use the titles' backdrops. Collections with no artwork to draw from get a plain colour title card.
- Drawn on your server with the image library Jellyfin already ships; nothing is downloaded or sent anywhere.
- Redrawn only when a collection's contents or look change, never on every sync.
- Settings: "Make and keep up to date" (default), "Only where there is none", or "Off"; style "Mosaic of posters" or "Colour title card".
- Per collection: "Keep my own artwork for this collection" (never touched), and an optional accent colour (#RRGGBB).
- Each rule on the settings page shows the collection's current poster.
- Note: in the default mode this replaces the collage Jellyfin makes for a collection by itself. Use "Only where there is none", or "Keep my own artwork" on a collection, if you want to keep an image.
- The settings page moved to a new address again (page version 3) so a cached copy of the old page can't be reused; the server keeps the newer artwork settings if an old page saves.

## 0.5.1 - Settings that stick

Fixed
- **The Christmas fix could be undone by an old cached settings page.** Browsers can keep showing an old copy of the settings page after an update. A save from that old page doesn't know the newer fields, so it silently reset "Fields that must match" and the public list on every rule. Now the settings page has a new address, so the old copy is never reused, and the server ignores the missing fields when a save comes from an old page.
- The upgrade now tightens the Christmas Movies rule even if you had changed its tags or settings (rules set to "All" matching are left alone).

New
- A warning on any rule where a single match is enough ("Loose rule: one stray tag is enough") with a one-click "Require 2 fields" button.
- The settings page title shows its version ("settings page 0.5.1, version 2"), so you can tell you are not looking at an old cached copy.

## 0.5.0 - Fixing false positives

Fixed
- **Items never actually left a collection.** The sync removed them and then saved an out-of-date copy of the collection, which put them straight back. A title that stopped matching, or that you excluded, now really comes out on the next sync. Every earlier version had this bug.
- The stock Christmas Movies rule put hundreds of unrelated titles in (James Bond, Mary Poppins, anything with a stray "christmas" tag or "santa" in the title). See below.

New
- **Public database lists (Wikidata).** A rule can use curated genre lists from Wikidata, such as every film with the genre "Christmas film" (about 1,700 titles, matched by IMDb or TMDB id). A title on the list counts as a match by itself. Search for any genre by name on the rule. Needs internet; only a genre id is sent, nothing about your library. The list is cached for a week and the last copy is used if Wikidata can't be reached. Turn it off with "Use the public Wikidata database" in settings.
- **Corrections.** Each rule has a "Corrections" section: titles you mark "Never include" are always left out, and "Always include" adds titles the rule misses. Search for a title there, or click "Not a match" in the preview.
- **Preview shows why** each title matched (genre, tag, title word, public database).
- **Fields that must match.** Require 2 or 3 of your filled-in fields instead of just 1, so one stray tag is no longer enough.
- A "Christmas (curated)" template.

Changed
- The stock Christmas Movies rule now needs the Wikidata "Christmas film" list, or two of genre, tag and title word. It is updated once when you upgrade, only if you haven't changed it. If you had edited it, adjust it by hand: set "Fields that must match" to 2 and add the "Christmas film" public list.
- The sync logs what it adds and removes for every rule.

## 0.4.0 - Runs on its own

- Collections are now built without you pressing anything: about a minute after the server starts, about two minutes after movies or shows are added, and again when their metadata changes (for example after a metadata refresh).
- The automatic genre and country collections are now on by default (only for genres and countries with at least 5 items; change that in settings). Settings saved by 0.3.x get them switched on once when you update; turn them off again if you don't want them and the choice sticks.
- New setting "Sync about a minute after the server starts".
- An automatic collection with exactly the same items as one of your own rules is skipped, so "Movies from Philippines" no longer appears next to "Filipino Movies".

## 0.3.0 - Much more control

New
- **Leave-out fields** on every rule: exclude genres, tags, countries or title words. A rule can also be only exclusions ("everything except Horror").
- **Audio language rule** (Korean, kor and ko all mean the same), read from the audio tracks of movies.
- **Automatic collections**: one per genre ("Comedy Movies") and/or one per country ("Movies from Japan"), with a minimum item count and an option to show them on the home screen.
- **Home row sorting**: newest, name, rating, date added or random, in either direction, set per rule.
- **Preview matches** button on each rule, and a "What is in my library" panel listing your genres, tags, countries, studios and ratings with counts. Click a value to add it to a field.
- **Templates** for common rules: kids and family, top rated, decades, Korean movies, Japanese anime, Filipino audio, Halloween, documentaries, recently added.
- **Auto-sync**: collections update about two minutes after new movies or shows are added (can be turned off).
- **Cleanup option**: delete a collection when its rule is removed or disabled. Off by default; media files are never touched.
- Unit tests for the matching, language and sorting logic.

Fixed
- Default rules came back and duplicated every time the settings were loaded. Existing duplicates are cleaned up on the first start with this version. If you had deleted the Christmas Movies rule before, it may come back once; delete it again.
- Home rows sorted by release date now fall back to the production year when an item has no full premiere date.

## 0.2.1 - Settings are easy to find

- Library Organizer now has its own entry in the dashboard sidebar. Before, the settings page only opened from a direct link, so it looked like the plugin had no settings.
- New "Save, then sync collections now" button on the settings page, so changes show up straight away instead of at the next 4 AM run.

## 0.2.0 - Home screen rows

- Each rule can now show up as a row on the home screen through the Home Screen Sections plugin. Turn it off per rule with "Show on home screen".
- New setting for how many items each home row shows (default 16).
- Home rows are registered every time the server starts, after a collection sync, and when you save settings.
- Without Home Screen Sections installed the plugin works as before and just skips the rows.

## 0.1.0 - First version

- Rule-based collections built from genres, tags, production countries, studios, official ratings, title keywords, year range and minimum rating.
- Rules can match on any filled field or require all of them.
- Per-rule item order inside a collection (premiere date or name) and a position number to order the collections themselves.
- Settings page in the dashboard and a daily "Sync organizer collections" task.
- Ships with example rules for Filipino Movies and Christmas Movies.
