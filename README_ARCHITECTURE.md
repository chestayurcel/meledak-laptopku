# Aetherfall dan persiapan interview UCP 3

**Tujuan pemain** adalah mempertahankan Aether Nexus dengan 20 HP hingga semua gelombang selesai. Tantangannya adalah membagi Mana antara membangun menara, meningkatkan level, dan menempatkan dua elemen agar mengenai musuh yang sama. Musuh yang lolos mengurangi HP sesuai jenisnya. Nexus yang mencapai 0 HP mengakhiri permainan.

**Hasil audit 17 Desember 2026.** Seluruh 17 gelombang selesai dalam simulasi Play Mode. Build Windows x64 berhasil dibuka dan dimainkan. Setelah audit, prefab [AudioManager](Assets/_Project/Prefabs/Environment/AudioManager.prefab) dilengkapi dengan tiga lagu dan 20 efek suara.

[Demo](#demo-dua-menit) · [Materi a sampai j](#pemetaan-materi-ucp-3) · [Arsitektur](#enam-pola-arsitektur) · [Reaksi](#reaksi-elemen) · [Latihan interview](#latihan-interview) · [Inspector](#pemeriksaan-inspector) · [Pengujian](#pengujian-dan-build-windows) · [Pengumpulan](#pengumpulan-ucp-3)

## Demo dua menit

1. Buka [MainMenu.unity](Assets/_Project/Scenes/MainMenu.unity) dengan **Unity 6000.6.0f1**. Tekan **Play** di Editor, lalu **Play** di menu game dan pilih **Outer Courtyard**. Pada simpanan baru, hanya stage pertama yang terbuka.
2. Klik fondasi batu **berbintang emas** di bawah belokan pertama yang naik, lalu tekan **1** untuk Frost Spire. Pilih titik di atas jalur mendatar terdekat dan tekan **2** untuk Ember Mortar. Kedua area tembak bertumpang tindih. Mana bergerak dari **200 → 130 → 30**.
3. Tekan **Start Wave Early** sebelum jeda 10 detik berakhir. Mana tetap **30** sampai ada pemasukan lain. Amati bar HP setelah serangan pertama, penanda aura dan tulisan **SHATTER!**. Saat satu Sentinel mati, pemain mendapat **12 Mana dan 25 skor**.
4. Pilih menara untuk menunjukkan jangkauan, harga peningkatan dan nilai jual. Tekan **Esc** sekali untuk menutup panel, lalu sekali lagi untuk menjeda. Lanjutkan permainan dan gunakan **Spasi** untuk berganti antara 1× dan 2×.
5. Jelaskan dua akhir yang mungkin. Setelah gelombang terakhir, semua musuh termasuk panggilan bos harus selesai diproses dan Nexus harus bertahan. Jika HP habis lebih dahulu, layar **NEXUS FALLEN** menawarkan **Retry**. Untuk memperagakan kekalahan, mulai ulang stage dan lewatkan pembangunan menara.

| Stage | Gelombang | Mana awal | Titik bangun | Panjang jalur | Kemunculan Abyssal Archon |
|---|---:|---:|---:|---:|---|
| Outer Courtyard | 5 | 200 | 8 | 32 unit | Gelombang 5, 4.400 HP |
| Inner Sanctum | 5 | 240 | 7 | 36 unit | Gelombang 5, 5.600 HP |
| Abyssal Core | 7 | 280 | 9 | 44 unit | Gelombang 4, 6.000 HP dan gelombang 7, 9.200 HP |

**Mulai lebih awal hanya memotong jeda.** Bonus 15 Mana telah dihapus. [WaveSpawner.StartWaveEarly](Assets/_Project/Scripts/Gameplay/WaveSpawner.cs#L75) mengubah sisa waktu menjadi nol dan memberi tahu HUD. [RunWaves](Assets/_Project/Scripts/Gameplay/WaveSpawner.cs#L83) tetap membayarkan `manaBonus` setelah gelombang bersih. Jika enam Sentinel pertama mati dan tidak ada transaksi lain, contoh di atas berakhir dengan **30 + 6 × 12 + 30 = 132 Mana** dan **150 skor**.

### Keseimbangan antarstage

Stage 1 mengenalkan kombinasi elemen. Di Stage 2, 240 Mana cukup untuk dua elemen berbeda. Stage 3 memberi tepat 280 Mana untuk membangun Frost, Ember dan Storm level 1. Menjelang akhir, sisakan titik tembak untuk menghadang Wisp yang melewati barisan depan dan bos yang mendekati Nexus.

| Stage | Mana per Wisp / Sentinel / Golem | HP reguler per gelombang, dalam persen dari HP dasar stage | Kecepatan gerak, dalam persen dari kecepatan dasar |
|---|---|---|---|
| 1 | 8 / 12 / 30 | 100, 100, 100, 170, 205 | 100 di semua gelombang |
| 2 | 7 / 10 / 25 | 100, 120, 145, 180, 215 | 100 di semua gelombang |
| 3 | 5 / 8 / 18 | 100, 130, 165, 200, 270, 330, 390 | 100, 100, 100, 105, 115, 125, 130 |

[Enemy.Configure](Assets/_Project/Scripts/Gameplay/Enemies/Enemy.cs#L42) menghitung HP dan kecepatan saat musuh muncul. Pengali di [WaveDataSO](Assets/_Project/Scripts/Data/WaveDataSO.cs) selalu mengacu pada nilai dasar, sehingga HP Sentinel pada gelombang terakhir Stage 3 adalah 200 × 390% = 780. Pengali ini juga berlaku bagi Wisp panggilan. Wisp panggilan tetap memberi 0 Mana. Bos menggunakan konfigurasi sendiri dan memberi 150 Mana saat dikalahkan.

Di Stage 1, tiga gelombang pertama memberi waktu untuk belajar membangun dan meningkatkan menara. Pada [gelombang 4](Assets/_Project/Data/Waves/Stage01_Wave04.asset), 19 musuh muncul dengan jeda 0,85 detik. Pada [gelombang 5](Assets/_Project/Data/Waves/Stage01_Wave05.asset), jeda antara 14 musuh reguler turun menjadi 0,75 detik. Setelah musuh terakhir muncul, pemain mendapat peringatan selama 2,5 detik sebelum Abyssal Archon memasuki jalur. Bos yang lolos mengurangi 5 dari 20 HP Nexus.

Mulai gelombang 4 di Stage 1 dan 2 serta gelombang 5 di Stage 3, musuh datang dalam enam kelompok berurutan. Golem muncul lebih dulu, diikuti Sentinel, Wisp, Sentinel, Golem dan Wisp. Pada gelombang terakhir Stage 3, musuh reguler muncul setiap 0,55 detik. Jumlah musuh, bonus akhir gelombang, biaya menara, reaksi dan syarat bintang tetap sama.

## Pemetaan materi UCP 3

Panduan UCP 3 mengizinkan kelompok memilih salah satu dari **d** dan **e**. Proyek ini memilih **d**. Trigger dan collider tetap dipakai untuk poin **b**. Tautan di bawah menuju implementasi yang dapat dibuka saat interview.

| Poin | Implementasi | Bukti yang bisa ditunjukkan |
|---|---|---|
| a. Player input | [BuildNode.LateUpdate dan SelectAt](Assets/_Project/Scripts/Gameplay/BuildNode.cs#L69) membaca mouse dan keyboard dari Input System. `EventSystem` menyaring klik di atas UI sebelum raycast 3D. | Klik titik kosong, gunakan **1** Frost, **2** Ember atau **3** Storm. Klik tombol HUD dan periksa bahwa titik di baliknya tidak terpilih. |
| b. Trigger dan collider | [BaseTower.OnTriggerEnter dan OnTriggerExit](Assets/_Project/Scripts/Gameplay/Towers/BaseTower.cs#L73) mengelola kandidat. [Nexus.OnTriggerEnter](Assets/_Project/Scripts/Gameplay/Nexus.cs#L22) memanggil `Enemy.ReachBase`. | Tunjukkan `BoxCollider` pada node dan `SphereCollider` di root musuh. Periksa `Is Trigger` serta `Rigidbody` kinematik pada menara dan Nexus. |
| c. Instantiate dan Destroy | [BuildNode.TryBuild dan TrySell](Assets/_Project/Scripts/Gameplay/BuildNode.cs#L158) membuat dan menjual menara. [WaveSpawner.Spawn](Assets/_Project/Scripts/Gameplay/WaveSpawner.cs#L150) membuat musuh. [Enemy.Despawn](Assets/_Project/Scripts/Gameplay/Enemies/Enemy.cs#L121) menjadwalkan penghapusan. | Amati Hierarchy saat menara dibuat, dijual, dan musuh mati. [FloatingText.FloatUp](Assets/_Project/Scripts/UI/FloatingText.cs#L24) juga menghapus teks setelah animasi. |
| d. Perpindahan dan perubahan **dipilih** | [Enemy.Update](Assets/_Project/Scripts/Gameplay/Enemies/Enemy.cs#L67) dan [Projectile.Update](Assets/_Project/Scripts/Gameplay/Projectile.cs#L45) menggunakan `Vector3.MoveTowards`. `BaseTower.Update` memakai `Quaternion.Slerp` dan [ScaleVisual](Assets/_Project/Scripts/Gameplay/Towers/BaseTower.cs#L59) mengubah skala. | Musuh berbelok di waypoint, turret mengikuti target, dan model membesar singkat saat dibangun atau ditingkatkan. |
| e. Physics **alternatif** | [BaseTower.Initialize](Assets/_Project/Scripts/Gameplay/Towers/BaseTower.cs#L28) dan `Nexus.Awake` mengatur `isKinematic` dan mematikan gravitasi. `Physics.OverlapSphere` mencari sasaran area. | Gerakan lintasan diatur kode. Peran fisika di sini adalah mendeteksi interaksi dan mencari objek sekitar. |
| f. Audio | [AudioManager.Awake](Assets/_Project/Scripts/Core/AudioManager.cs#L30) membuat dua `AudioSource`. `OnSceneLoaded`, `SetBossMusic` dan `PlaySfx` mengatur pemutaran. [SettingsUI](Assets/_Project/Scripts/UI/SettingsUI.cs#L17) menghubungkan kontrol. | Turunkan **Effects** lalu klik **Back** untuk mendengar perubahan volume tombol. Musik tetap berjalan. Uji **Music** dan **Mute**, lalu dengarkan pergantian lagu saat bos muncul. |
| g. Coroutine | [WaveSpawner.Countdown](Assets/_Project/Scripts/Gameplay/WaveSpawner.cs#L125), [ElementalHandler.Burn](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L169), [BossEnemy.ArcaneSurge](Assets/_Project/Scripts/Gameplay/Enemies/BossEnemy.cs#L24). | Jeda menghentikan waktu pertempuran. `AudioManager.SaveAfterDelay` memakai waktu nyata sehingga pengaturan tetap tersimpan saat jeda. |
| h. User Interface | [HUDManager.OnEnable dan OnDisable](Assets/_Project/Scripts/UI/HUDManager.cs#L27), [NodeUI.Refresh](Assets/_Project/Scripts/UI/NodeUI.cs#L79), [ResultUI.Show](Assets/_Project/Scripts/UI/ResultUI.cs#L34). | Tunjukkan saldo, tombol nonaktif saat Mana kurang, label MAX di level 3, dan panel hasil. |
| i. Scene flow | [SceneController.LoadStage dan Load](Assets/_Project/Scripts/Core/SceneController.cs#L32) memeriksa akses dan scene terdaftar. [EditorBuildSettings](ProjectSettings/EditorBuildSettings.asset) menyimpan urutannya. | `MainMenu → LevelSelect → Stage01/02/03`. Pause, Guide, Settings dan hasil adalah panel. Uji **Next Stage**, **Replay**, **Retry** dan kembali ke menu. |
| j. Data persistence | [SaveSystem](Assets/_Project/Scripts/Core/SaveSystem.cs#L19) membaca JSON, `RecordVictory` mencatat hasil, dan `Save` menulis berkas sementara sebelum mengganti berkas lama. | Menang, tutup aplikasi, buka lagi. Bintang, rekor, stage terbuka, volume, mute dan pilihan layar tetap tersedia. |

## Enam pola arsitektur

**Alur satu tembakan.** [GameManager.Start](Assets/_Project/Scripts/Core/GameManager.cs#L22) memasang pendengar sebelum memulai ekonomi dan gelombang. Ketika musuh masuk jangkauan, `BaseTower.PickTarget` mengutamakan indeks waypoint paling maju, lalu jarak tersisa terpendek ke waypoint berikutnya. `Attack → Fire → Projectile.Launch` mengirim peluru. Saat mengenai musuh, [Enemy.ReceiveHit](Assets/_Project/Scripts/Gameplay/Enemies/Enemy.cs#L93) memproses elemen lalu damage dasar. Kematian menghasilkan event melalui `WaveSpawner.Resolve`. `GameManager.RewardKill` membayar Mana dan skor. Jalur musuh lolos memanggil `DamageNexus`.

| Pola | Cara kerja dan alasan teknis |
|---|---|
| 1. Component-Based Design | `Enemy.Initialize` mengambil [ElementalHandler](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L25) pada musuh yang sama. Tiap musuh punya aura, timer, dan cooldown sendiri. Pemisahan ini memungkinkan aturan reaksi berubah tanpa mengubah gerak di `Enemy.Update`. |
| 2. Inheritance dan polymorphism | [BaseTower.Fire](Assets/_Project/Scripts/Gameplay/Towers/BaseTower.cs#L130) membagi alur peluncuran. [FrostSpireTower](Assets/_Project/Scripts/Gameplay/Towers/FrostSpireTower.cs), [EmberMortarTower](Assets/_Project/Scripts/Gameplay/Towers/EmberMortarTower.cs) dan [StormObeliskTower](Assets/_Project/Scripts/Gameplay/Towers/StormObeliskTower.cs) mengisi `Attack`. Ember meneruskan radius ledakan. `BossEnemy` mewarisi gerak dan HP dari `Enemy`, lalu mengkhususkan `Configure`, `OnSpawn` dan `OnSurvivedHit`. Ini menjaga satu aturan dasar untuk target dan kematian. |
| 3. ScriptableObject | [TowerDataSO.GetLevel](Assets/_Project/Scripts/Data/TowerDataSO.cs#L82) menyediakan statistik per level. [WaveDataSO](Assets/_Project/Scripts/Data/WaveDataSO.cs) menyimpan grup, interval, bonus dan bos. [ReactionConfigSO](Assets/_Project/Scripts/Data/ReactionConfigSO.cs) menyimpan parameter reaksi. Desainer bisa mengubah nilai bersama di Inspector. HP saat ini dan level tiap menara tetap milik objek yang bermain. |
| 4. Object pooling | [ObjectPool.Get dan Release](Assets/_Project/Scripts/Core/ObjectPool.cs#L19) memakai `Queue<GameObject>` untuk objek tersedia dan `HashSet<GameObject>` untuk objek yang sedang dipakai. Pool membuat peluru saat stok kosong. Setelah kembali, [Projectile.ResetForPool](Assets/_Project/Scripts/Gameplay/Projectile.cs#L84) membersihkan target, data dan daftar korban. Ini mengurangi pembuatan berulang dan mencegah peluru yang sama dipinjam dua kali. |
| 5. Observer Pattern | `EconomyManager.OnManaChanged` memicu pembaruan HUD dan pilihan node. `BuildNode.OnNodeSelected` dan `OnSelectionCleared` mengendalikan [NodeUI](Assets/_Project/Scripts/UI/NodeUI.cs#L39). [BossHealthBarUI](Assets/_Project/Scripts/UI/BossHealthBarUI.cs#L24) mengikuti event bos. UI berlangganan saat aktif dan melepasnya saat nonaktif. Logika permainan tetap bisa berjalan tanpa mencari label tiap frame. |
| 6. Serialisasi JSON | [SaveData dan StageSaveData](Assets/_Project/Scripts/Data/StageSaveData.cs) menyimpan nilai sederhana yang bisa diproses `JsonUtility`. [SaveSystem.RecordVictory](Assets/_Project/Scripts/Core/SaveSystem.cs#L48) mengambil nilai maksimum skor dan bintang secara terpisah. Skor tinggi dan bintang terbaik dapat berasal dari sesi berbeda. Berkas dapat dibaca untuk diagnosis, tetapi pemain juga dapat mengeditnya. |

[GameManager.Finish](Assets/_Project/Scripts/Core/GameManager.cs#L73) memeriksa `IsFinished`, mengembalikan waktu ke 1×, menghentikan spawner, mencatat kemenangan dan mengirim `OnGameEnded`. **20 HP memberi 3 bintang, 11–19 memberi 2, 1–10 memberi 1, dan 0 berarti kalah.** Kekalahan tidak menimpa rekor. Stage ketiga menyembunyikan **Next Stage**.

## Reaksi elemen

**Yang simetris adalah jenis reaksi.** [ElementalHandler.ApplyHit](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L31) memeriksa elemen yang tidak ada dalam pasangan. Ketika dua elemen berbeda sudah diketahui, ketiadaan Storm berarti Frost dan Ember. Ketiadaan Ember berarti Frost dan Storm. Kombinasi tersisa adalah Ember dan Storm. Cara ini berlaku untuk tepat tiga elemen.

1. Serangan pertama menempelkan aura selama **4 detik**. Serangan sejenis memperbarui timer. Aura yang habis kembali ke `None`.
2. Serangan berbeda saat aura masih aktif mengunci nomor frame, memulai cooldown **1,2 detik per musuh**, lalu mengosongkan aura sebelum menjalankan reaksi. Selama kunci aktif, damage dasar serta efek dasar Frost atau Ember tetap diproses, tetapi aura baru tidak terpasang.
3. [ReactionConfig](Assets/_Project/Data/Reactions/ReactionConfig.asset) menentukan damage reaksi dari level **serangan kedua**. Contoh pada target yang cukup kuat, Frost Lv.1 disusul Ember Lv.3 menghasilkan tambahan **210**. Urutan sebaliknya menghasilkan **75**. Keduanya tetap Thermal Shatter. Angka ini belum termasuk damage dasar dan Burn.

| Pasangan dalam urutan mana pun | Hasil pada level pemicu 1 / 2 / 3 | Rincian implementasi |
|---|---|---|
| Frost + Ember | **Thermal Shatter** memberi 75 / 130 / 210 pada satu target. | `ClearChill` menghentikan perlambatan. Burn memiliki timer sendiri. Muncul `SHATTER!` dan partikel jika prefab tersedia. |
| Frost + Storm | **Superconduct** memberi 35 / 60 / 95 per sasaran. | [Superconduct](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L97) mencari tetangga terdekat dalam radius 3,2 dari korban terakhir. Batas 3 / 4 / 5 sasaran **termasuk korban pertama** ditentukan oleh level Storm, meski Storm datang lebih dahulu. |
| Ember + Storm | **Overload** memberi 30 / 55 / 90 per sasaran. | [Overload](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L135) berpusat pada korban awal, radius 2,6. Stun berlangsung 0,5 / 0,65 / 0,8 detik. Setiap korban dihitung sekali. |

**Contoh untuk bos.** [BossEnemy](Assets/_Project/Scripts/Gameplay/Enemies/BossEnemy.cs#L8) mengalikan kekuatan slow dan durasi stun dengan 0,5. Frost Lv.3 memperlambat bos 22,5% dan Overload Lv.3 memberi stun 0,4 detik. `ArcaneSurge` membersihkan efek dan menaikkan kecepatan menjadi 1,5× selama 2,5 detik. [ClearEffects](Assets/_Project/Scripts/Gameplay/ElementalHandler.cs#L224) mempertahankan cooldown reaksi selama pemilik masih hidup.

Jika bos **masih hidup dan HP turun di bawah 50%**, `OnSurvivedHit` memanggil Wisp satu kali. Jumlahnya 3, 4, 4, dan 5 sesuai urutan kemunculan bos. [Enemy.Initialize](Assets/_Project/Scripts/Gameplay/Enemies/Enemy.cs#L29) membuat hadiah Mana panggilan menjadi 0. Skor Wisp tetap berlaku. `WaveSpawner` menunggu semua panggilan selesai meski bos sudah mati.

## Latihan interview

Saat menjawab, sebutkan perubahan kode, tunjukkan akibatnya di layar, lalu jelaskan penyebabnya.

| Pertanyaan | Jawaban yang dapat diuji |
|---|---|
| 1. Apa yang terjadi jika pengecekan `IsPointerOverGameObject` di `BuildNode.LateUpdate` dihapus? | Klik HUD juga dapat mencapai `SelectAt`. Node di balik tombol bisa terpilih, atau seleksi yang sedang terbuka bisa terhapus saat raycast tidak menemukan node. |
| 2. Bagaimana jika `BoxCollider` node dijadikan trigger? | `BuildNode.SelectAt` menggunakan `QueryTriggerInteraction.Ignore`. Node masih terlihat tetapi klik 3D tidak memilihnya. Collider trigger justru diperlukan untuk sensor menara. |
| 3. Mengapa menara bisa gagal menembak setelah model diganti? | `BaseTower.OnTriggerEnter` meminta `SphereCollider` dengan komponen `Enemy` pada objek collider yang sama. Memindahkan collider musuh ke child tanpa `Enemy` membuat musuh gagal masuk daftar kandidat. |
| 4. Bagaimana jika `BaseTower.ApplyLevel` tidak memperbarui `sensor.radius`? | Statistik dan lingkaran `BuildNode.ShowRange` dapat menunjukkan jarak baru, sedangkan deteksi dan `PickTarget` masih memakai jangkauan lama. Uji dengan musuh di antara kedua radius. |
| 5. Mengapa biaya harus diperiksa di `BuildNode.TryBuild` meski tombol sudah dinonaktifkan? | Tombol angka juga memanggil metode ini. [EconomyManager.TrySpend](Assets/_Project/Scripts/Core/EconomyManager.cs#L19) menolak saldo kurang sebelum `Instantiate`. Jika pemeriksaan dilewati, jalur keyboard bisa membangun gratis. |
| 6. Apa akibat menghapus `inUse.Remove` sebagai syarat di `ObjectPool.Release`? | Pelepasan ganda dapat memasukkan referensi yang sama dua kali ke antrean. Dua tembakan berikutnya bisa berbagi objek dan `Projectile.Launch` kedua menimpa target pertama. |
| 7. Apa akibat menghilangkan `victims.Clear()` dari `Projectile.ResetForPool`? | [Projectile.Explode](Assets/_Project/Scripts/Gameplay/Projectile.cs#L68) dapat memproses musuh yang masih hidup dari ledakan sebelumnya meskipun kini di luar radius. |
| 8. Apa yang berubah jika `reactionCooldown` diatur ke 0? | Perlindungan jangka waktu 1,2 detik hilang setelah coroutine dilanjutkan. `reactionFrame` masih menolak reaksi kedua dalam frame yang sama. Uji beberapa menara cepat pada satu Golem. |
| 9. Mengapa menyimpan `stormTargets` sebelum memeriksa pasangan? | Storm bisa menjadi serangan pertama. Tanpa penyimpanan itu, Frost yang memicu Superconduct kemudian tidak mengetahui batas lompatan dari Storm. Contoh Storm Lv.3 lalu Frost Lv.1 dapat mengenai sampai lima musuh dengan tambahan 35 per musuh. |
| 10. Bagaimana jika `WaveSpawner.Resolve` tidak menghapus musuh dari `active`? | `RunWaves` menunggu selama jumlah anggota masih positif. Model terakhir bisa sudah hilang tetapi bonus, gelombang berikutnya dan kemenangan tidak pernah diproses. |
| 11. Apa akibat menghapus pelepasan event di `NodeUI.OnDisable`? | Event statis `BuildNode` dapat tetap memegang referensi panel lama. Seleksi berikutnya dapat memanggil fungsi dua kali atau menyentuh komponen yang sudah dihancurkan. |
| 12. Apa akibat menghapus reset waktu di `SceneController.Load`? | `Restart Stage` dari Pause dapat membuka stage baru dengan `Time.timeScale` masih 0. Hitung mundur dan gerakan berhenti. `GameManager.Finish` membantu saat menang atau kalah, tetapi jalur restart dari Pause tidak melewati `Finish`. |
| 13. Apa akibat mengganti `Mathf.Max` dengan penugasan langsung di `SaveSystem.RecordVictory`? | Mengulang stage dengan 1 bintang dapat menimpa catatan 3 bintang. Mengulangi dengan skor rendah juga dapat menghapus rekor jika skor langsung ditimpa. |

## Pemeriksaan Inspector

### Memeriksa hubungan objek

Gunakan [Stage01](Assets/_Project/Scenes/Stage01.unity) sebagai contoh. [Wizard](Assets/_Project/Scripts/Editor/AetherfallSetupWizard.cs#L70) membuat aset yang belum ada dan melewati scene yang sudah tersimpan. Menjalankan **Tools → Aetherfall → Setup Prototype** lagi tidak otomatis memperbaiki referensi yang dilepas pada scene lama.

| Objek | Periksa di Inspector | Gejala jika keliru |
|---|---|---|
| `Stage Systems` | `GameManager` merujuk ke `EconomyManager`, `Nexus` dan `WaveSpawner`. Nomor stage sesuai scene. `ObjectPool.prefab` menunjuk [Projectile](Assets/_Project/Prefabs/Projectiles/Projectile.prefab). | Saldo awal salah, stage gagal mulai, atau peluru gagal dibuat. |
| `Route` dan `WaveSpawner` | `WaypointPath.points` berurutan dari gerbang ke Nexus. Periksa [aset wave](Assets/_Project/Data/Waves), reaksi, Shatter, Lightning, serta prefab bos dan panggilan pada wave bos. | `WaveSpawner.ValidWave` menolak grup tidak valid. Posisi atau urutan titik salah mengubah jalur musuh. |
| `Build Nodes` | Pada **instance dalam scene**, sambungkan `game` dan `projectilePool`. Prefab node menyediakan tiga menara, `rangeIndicator` dan `BoxCollider`. Tiap menara memakai [data](Assets/_Project/Data/Towers) dengan elemen yang sesuai. | Klik, pilihan menara, atau transaksi gagal. Referensi ke sistem scene memang diisi pada instance. |
| `Canvas` dan `EventSystem` | Satu `InputSystemUIInputModule`, `GraphicRaycaster`, skala 1920 × 1080, kamera bertag `MainCamera`. Periksa `HUDManager.enemyUIPrefab`, `textPrefab`, `BossHealthBarUI.spawner`, panel hasil dan jeda. | Klik tidak diterima, bar hilang, atau panel tidak muncul kembali. Pengendali panel harus tetap aktif saat child disembunyikan. |

### Model 3D dan kredit

Sepuluh prefab memakai [koleksi mesh, material dan animasi Unity](Assets/_Project/Art/Models/Collection). Semua mesh berada di bawah `Visual`. Aset sudah dikonversi dari GLB sehingga proyek dapat dibuka tanpa memasang pengimpor glTF. [Shader Faceted](Assets/_Project/Art/Models/Collection/Faceted.shader) membaca warna vertex dan intensitas cahaya pada kanal alpha.

| Peran di Aetherfall | Model dan pembuat | Penyesuaian |
|---|---|---|
| Frost Spire | [Frost Tower](https://grab3d.com/models/buildings/frost-tower/) dari Grab3D | Kristal biru berputar bersama turret. |
| Ember Mortar | [Fire Brazier Tower](https://grab3d.com/models/buildings/fire-brazier-tower/) dari Grab3D | Mangkuk api dan bara oranye mengikuti arah bidikan. |
| Storm Obelisk dan proyektil | [Crystal Tower](https://grab3d.com/models/buildings/crystal-tower/) dari Grab3D | Bagian atas berwarna ungu. Kristal lepas `gem_floating` juga dipakai sebagai proyektil dengan warna sesuai elemen penembak. |
| Aether Nexus | [Defense Core Crystal](https://grab3d.com/models/props/defense-core-crystal/) dari Grab3D | Kristal utama dan kristal sudut menjadi cyan. Kristal utama melayang di atas alas. |
| Build Node | [Stone Tower Base](https://grab3d.com/models/buildings/tower-base-stone/) dari Grab3D | Fondasi kosong tersembunyi saat dibangun dan muncul kembali saat menara dijual. |
| Void Wisp | [Ghost Skull](https://poly.pizza/m/TX8r9WBXpe) oleh Quaternius | Warna ungu dan animasi terbang. |
| Corrupted Sentinel | [Skeleton](https://poly.pizza/m/yq5ATpujSt) oleh Quaternius | Kerangka bersenjata dengan animasi lari. |
| Obsidian Golem | [Furnace-Mouthed Lava Golem](https://polyfork.dev/asset/furnace-golem-base) oleh [Polyfork](https://polyfork.dev/), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | Bagian tubuh dan pakaian digabung. Skala, warna vertex, kerangka dan klip jalan disesuaikan untuk Unity. |
| Abyssal Archon | [Lich](https://grab3d.com/models/creatures/lich/) dari Grab3D | Mesh statis disederhanakan menjadi 20.739 segitiga. Gerak melayang dibuat di Unity. |

Model Grab3D dan Quaternius di atas berstatus [CC0](https://creativecommons.org/publicdomain/zero/1.0/). Lich berasal dari koleksi [High Detail Grab3D](https://grab3d.com/how-we-make-models/) yang menggunakan AI untuk membuat model dasar. Pertahankan kredit Polyfork, tautan lisensi dan keterangan perubahan saat membagikan aset Golem.

[EnemyMotion](Assets/_Project/Scripts/Gameplay/Enemies/EnemyMotion.cs) menyesuaikan kecepatan klip tiga musuh reguler dengan `Enemy.Speed`. Posisi musuh tetap mengikuti waypoint. Dasar menara diam ketika `Turret` berputar dan `Muzzle` tetap menjadi titik tembak. [BuildNode](Assets/_Project/Scripts/Gameplay/BuildNode.cs) menyembunyikan hanya child `Visual` fondasi sehingga pemain tetap bisa memilih menara.

### Lantai dan dekorasi arena

Ketiga arena memakai [mesh, tekstur dan material lokal](Assets/_Project/Art/Arena). Setiap scene menyimpan satu prefab dekorasi di bawah `Courtyard`. Untuk mengatur posisi satu objek, buka prefab stage terkait. Dekorasi hanya memiliki Transform, MeshFilter dan MeshRenderer sehingga tidak menambah collider pada titik bangun.

| Scene | Lantai | Prefab dan jumlah dekorasi |
|---|---|---|
| [Stage 1](Assets/_Project/Scenes/Stage01.unity) | [Rumput hijau](Assets/_Project/Art/Arena/Garden.png) dengan bunga kecil | [GardenDecor](Assets/_Project/Prefabs/Environment/GardenDecor.prefab) · 55 |
| [Stage 2](Assets/_Project/Scenes/Stage02.unity) | [Batu terakota](Assets/_Project/Art/Arena/Fortress.png) dengan retakan dan lumut | [FortressDecor](Assets/_Project/Prefabs/Environment/FortressDecor.prefab) · 43 |
| [Stage 3](Assets/_Project/Scenes/Stage03.unity) | [Batuan biru laut](Assets/_Project/Art/Arena/CrystalRuins.png) dengan guratan cyan | [CrystalRuinsDecor](Assets/_Project/Prefabs/Environment/CrystalRuinsDecor.prefab) · 23 |

Pola lantai dibuat secara prosedural lalu disimpan sebagai PNG 2048 × 1024. UV pada `FloorSlab` memetakan sumbu X dan Z ke tekstur. Garis tepi jalan mengikuti rute setiap stage pada tekstur masing-masing. Jika rute diubah, sesuaikan garis tersebut. Jalur krem memakai material Path yang sudah ada. Di Stage 3, satu ubin dekat Nexus diperpanjang untuk menutup celah antarsambungan.

Sembilan model dekorasi berasal dari Grab3D dengan lisensi [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). Mesh disederhanakan dan warna permukaan dikonversi menjadi warna vertex untuk material AetherfallModels.

- Taman memakai [Grass Clump](https://grab3d.com/models/nature/grass-clump/), [Bush](https://grab3d.com/models/nature/bush/) dan [Rocky Outcrop](https://grab3d.com/models/nature/rocky-outcrop/).
- Benteng memakai [Ruin Archway](https://grab3d.com/models/buildings/ruin-archway/), [Broken Column Stump](https://grab3d.com/models/buildings/broken-column-stump/) dan [Ivy Covered Wall Ruin](https://grab3d.com/models/buildings/ivy-covered-wall-ruin/) bersama rumput dan bebatuan.
- Reruntuhan memakai [Dead Tree](https://grab3d.com/models/nature/dead-tree/), [Ruin Wall Segment](https://grab3d.com/models/buildings/ruin-wall-segment/) dan [Crystal Cluster](https://grab3d.com/models/nature/crystal-cluster/) bersama pilar patah.

### Mengganti model Visual

1. Impor model 3D ke [Art/Models](Assets/_Project/Art/Models). Untuk model buatan AI, ekspor ke FBX atau gunakan format yang sudah bisa diimpor proyek. Buka prefab terkait di [Prefabs](Assets/_Project/Prefabs) dalam Prefab Mode.
2. Pertahankan root, script, collider, `Rigidbody` dan child bernama persis `Visual`. Tempatkan model di bawah `Visual`. Lepas hanya mesh yang digantikan. Sesuaikan pivot, rotasi dan skala pada model. Arah depan mengikuti sumbu lokal +Z.
3. Pada menara, pertahankan child `Turret` dan `Muzzle` atau hubungkan kembali `BaseTower.turret` dan `muzzle`. Pada proyektil, `Projectile.Awake` mengambil renderer di bawah `Visual`. Periksa warna elemen setelah material diganti.
4. Simpan prefab dan uji di stage. Pastikan proyektil keluar dari ujung senjata, lingkaran tetap sesuai jangkauan, HP terlihat di atas musuh, dan animasi pembesaran tidak mengubah collider root.

### Musik latar dan kredit

Ketiga lagu berasal dari OpenGameArt. Para pembuatnya merilis lagu dengan [CC0 1.0](https://creativecommons.org/publicdomain/zero/), sehingga musik boleh diubah dan dibagikan bersama game maupun kode sumber. Berkas di [Audio/BGM](Assets/_Project/Audio/BGM) menggunakan WAV stereo 44,1 kHz. Volume disesuaikan dan ujung setiap klip diperhalus selama 2 milidetik untuk mengurangi bunyi klik saat mengulang. Unity memutar musik dengan Vorbis dalam mode **Streaming**.

| Slot | Judul dan sumber | Pembuat | Kapan diputar |
|---|---|---|---|
| `BGM_Menu` | [Once Upon a Time](https://opengameart.org/content/once-upon-a-time-loop) | TAD | Musik berlanjut dari MainMenu ke LevelSelect. |
| `BGM_Gameplay` | [Hope](https://opengameart.org/content/hopeorchestral-battle-music) | MintoDog | Saat masuk stage dan setelah bos dikalahkan atau mencapai Nexus. |
| `BGM_Boss` | [Determined Pursuit](https://opengameart.org/content/determined-pursuit-epic-orchestra-loop) | Emma_MA | Saat bos muncul di jalur. |

### Efek suara dan kredit

Folder [Audio/SFX](Assets/_Project/Audio/SFX) berisi 20 berkas WAV mono 44,1 kHz. Nama setiap berkas sesuai dengan slot di Inspector. Unity memuat klip pendek ini dalam format PCM. `PlaySfx` memanggil `PlayOneShot` agar suara tembakan, benturan dan reaksi bisa bertumpuk. Volume tembakan lebih rendah daripada peringatan bos karena beberapa menara bisa menembak sekaligus.

| Kelompok | Jumlah | Peristiwa |
|---|---:|---|
| Antarmuka | 3 | Klik, transaksi ditolak, gelombang dimulai |
| Menara | 3 | Bangun, tingkatkan, jual |
| Serangan | 3 | Frost, Ember, Storm |
| Reaksi | 3 | Shatter, Superconduct, Overload |
| Pertempuran | 2 | Musuh dikalahkan, Nexus terkena serangan |
| Bos | 4 | Peringatan, Arcane Surge, pemanggilan musuh, kematian bos |
| Hasil stage | 2 | Menang, kalah |

Sampel berikut tersedia dengan [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). Sampel dipotong, diubah tinggi nadanya, dipadukan dan disesuaikan volumenya untuk Aetherfall.

- [Interface Sounds](https://opengameart.org/content/interface-sounds) oleh Kenney mencakup bunyi klik, kaca dan kesalahan.
- [80 CC0 RPG SFX](https://opengameart.org/content/80-cc0-rpg-sfx) oleh rubberduck menyediakan bunyi koin, batu, logam, api dan makhluk.
- [Freeze Spell](https://opengameart.org/content/freeze-spell-0) oleh artisticdude digunakan untuk Frost, Shatter dan kematian bos.
- [Electricity Game Sound Pack](https://opengameart.org/content/electricity-game-sound-pack) oleh faxcorp menyediakan percikan listrik, benturan perisai dan ledakan.
- [VSCO 2 Community Edition](https://versilian-studios.com/vsco-community/) oleh Versilian Studios menyediakan [sampel instrumen](https://github.com/sgossner/VSCO-2-CE/tree/440300901dfe9275fd84e0b7763af1f8443ae62e). Nada harpa, glockenspiel, trompet, horn dan perkusi dirangkai untuk memberi tanda saat gelombang dimulai, bos mendekat dan stage berakhir.

### Mengganti musik atau efek suara

1. Impor musik ke [Audio/BGM](Assets/_Project/Audio/BGM) dan efek ke [Audio/SFX](Assets/_Project/Audio/SFX). Gunakan klip yang boleh didistribusikan bersama game.
2. Buka **Assets → _Project → Prefabs → Environment → AudioManager** di luar Play Mode. Seret klip ke slot yang sesuai. Jika `BGM_Boss` dikosongkan, `SetBossMusic` memakai musik permainan. Simpan prefab agar semua scene memakai referensi yang sama.
3. Saat mengganti efek, jaga durasi tembakan tetap pendek. Peringatan bos berlangsung 2,5–3 detik. Klip kemenangan memberi jeda awal sekitar 0,23 detik agar kematian bos masih terdengar.
4. Jalankan dari MainMenu. Uji musik menu, musik saat bermain, efek tombol, tembakan dan reaksi. Turunkan **Music** dan **Effects** secara terpisah, aktifkan **Mute**, tutup lalu buka lagi game. `PlaySfx` melewati klip kosong sehingga Console yang bersih saja belum membuktikan suara terdengar. Buat ulang build setelah klip dipasang.

## Pengujian dan build Windows

### Uji arena

Dalam dua simulasi Play Mode dengan progres terpisah, seluruh 17 gelombang selesai dengan 20 HP dan tiga bintang per stage. Skor akhir tetap 2.215, 3.460 dan 6.415. Pengujian memakai raycast dari kamera melalui fungsi pemilihan BuildNode untuk memeriksa 24 titik bangun. Posisi 28 waypoint dan 121 dekorasi sesuai rancangan. Console selama simulasi mencatat 0 error dan 0 peringatan.

Build Windows x64 di `Builds/Aetherfall-Arena` berhasil dengan 0 error dan 500 peringatan shader (499 Sentis, 1 TextMeshPro). Semua 22 berkas aset arena dan 23 klip audio masuk dalam laporan build. Pada awal build, Unity Pipeline sempat gagal menulis berkas status sementara karena terkunci. Status akhir dan laporan build keduanya menunjukkan `Succeeded`. Pengujian permainan versi arena dilakukan di Editor.

### Uji model 3D

Simulasi Play Mode memakai progres terpisah pada langkah waktu 1/30 detik. Ketiga stage selesai dengan 20 HP dan tiga bintang. Jumlah musuh yang dikalahkan berturut-turut 66, 117 dan 211, termasuk bos serta panggilannya. Ketiga warna proyektil muncul di setiap stage. Pemeriksaan terpisah mencakup gerak kerangka, referensi turret, warna cyan Nexus serta fondasi saat membeli dan menjual menara.

Console selama simulasi 17 gelombang mencatat 0 error dan 0 peringatan. Build Windows x64 di `Builds/Aetherfall-3D` berhasil dengan 0 error dan 500 peringatan shader, terdiri dari 499 terkait Sentis dan satu terkait TextMeshPro. Build memuat 14 mesh model, lima klip animasi, tiga lagu dan 20 efek suara. Pengujian permainan versi ini dilakukan di Editor. Saat Editor ditutup, log mencatat peringatan alokasi `JobTempAlloc` yang penyebabnya belum dipastikan.

### Uji keseimbangan Stage 1

Simulasi Play Mode memakai progres sementara. Nomor titik bangun dihitung dari kiri ke kanan. Frost di titik 2 dan Ember di titik 1 menjadi pasangan awal. Sebelum revisi, kedua menara level 3 menghentikan bos di sekitar 36% jalur pada langkah waktu 1/30 detik dan Nexus tetap memiliki 20 HP.

| Strategi setelah revisi | Langkah 1/30 detik | Langkah 1/60 detik |
|---|---|---|
| Frost dan Ember ditingkatkan sampai level 3 segera setelah Mana cukup | Bos lolos, 15 HP, 2 bintang | Bos lolos, 15 HP, 2 bintang |
| Tambah Storm di titik 3, belanja hanya saat jeda, level akhir 3/3/2 | Bos kalah di 64% jalur, 3 bintang | Bos kalah di 53% jalur, 3 bintang |
| Tambah Frost di titik 5 dan Ember di titik 6, belanja hanya saat jeda, level akhir 3/2/2/2 | Bos kalah di 82% jalur, 3 bintang | Bos kalah di 71% jalur, 3 bintang |

Dalam uji tambahan pada langkah 1/30 detik, pasangan awal yang dibiarkan di level 1 memasuki gelombang 4 dengan 20 HP. Nexus tersisa 7 HP setelah gelombang itu dan jatuh pada gelombang 5. Persentase jalur dibulatkan dan dapat berubah mengikuti waktu serangan.

### Uji keseimbangan Stage 3

Simulasi Play Mode memakai progres terpisah. Urutan pembangunan dimulai dari Frost, Ember dan Storm di bagian awal jalur. Ketiga menara dinaikkan ke level 2, lalu level 3. Strategi yang diperluas mengulang urutan elemen tersebut ke arah Nexus dan memaksimalkan satu menara tambahan sebelum membangun berikutnya.

| Strategi | Hasil simulasi |
|---|---|
| Sebelum revisi, tiga menara maksimal | Menang dengan 20 HP dan 2.409 Mana tersisa. |
| Setelah revisi, berhenti pada tiga menara maksimal | Kalah di gelombang 7. |
| Setelah revisi, terus berbelanja saat Mana cukup | Enam menara level 3 dan satu level 2. Menang dengan 20 HP dan 154 Mana tersisa. |
| Setelah revisi, hanya berbelanja saat jeda | Lima menara level 3 dan satu level 1. Menang dengan 4 HP. |

Tabel memakai langkah waktu simulasi 0,05 detik. Dengan langkah 1/30 detik, susunan tiga menara juga kalah dan susunan tujuh menara kembali mendapat tiga bintang. Pada 1/60 detik, tiga menara masih bisa menang tipis dengan 4 HP. Urutan serangan dan reaksi dapat berubah mengikuti waktu pembaruan game.

Dalam uji tambahan pada 1/30 detik, tujuh menara Frost dan Ember yang dipasang berselang-seling mendapat tiga bintang. Strategi Storm saja kalah di gelombang 2. Hasil tersebut berlaku untuk posisi dan urutan pembelian yang diuji. Pemain bebas memilih susunan lain.

### Uji efek suara dengan musik terpasang

Dalam Play Mode, 85 pemeriksaan lulus pada pemutaran efek, kontrol audio, transaksi menara, pertempuran dan hasil stage. Setiap klip menghasilkan sinyal di `AudioListener` saat diuji sendiri. **Mute** menurunkan sinyal ke nol. Sebanyak 15 pemeriksaan tambahan menguji Shatter, Superconduct dan Overload pada tiga musuh berbeda di Stage01. Kedua simulasi menggunakan progres sementara.

Build Windows x64 berhasil dengan 0 error dan 500 peringatan shader, terdiri dari 499 terkait Sentis dan satu terkait TextMeshPro. Laporan build mencantumkan 20 efek dan tiga lagu. Pemutaran diuji di Editor. Periksa suara pada komputer tujuan sebelum demo.

### Uji musik setelah audit

Sebanyak 33 pemeriksaan Play Mode lulus dengan progres uji terpisah. Musik menu berlanjut ke LevelSelect, musik permainan dimulai di Stage01, lalu musik bos mengambil alih pada gelombang kelima. Setelah bos kalah, musik permainan kembali. Ketiga lagu melewati titik pengulangan. Penggeser **Music** mengubah volume dan **Mute** menurunkan sinyal keluaran hingga nol.

Build Windows x64 dengan musik berhasil dengan 0 error dan 510 peringatan shader. Laporan build mencantumkan ketiga lagu. Uji pemutaran di atas dilakukan di Editor. Periksa juga suara melalui pengeras suara komputer yang akan dipakai untuk demo.

### Hasil audit 17 Desember 2026

Versi permainan yang diuji adalah revisi Git `f2d62a4`, dengan tombol mulai lebih awal tanpa bonus Mana. Pengujian otomatis memakai skrip sementara dan progres terpisah di Editor. Angka di bawah berasal dari satu rangkaian uji. Skor dapat berubah mengikuti strategi pemain.

| Lingkup | Bukti | Batas pemeriksaan |
|---|---|---|
| Editor | **466 pemeriksaan lulus**. Lima scene aktif dan berurutan, 15 prefab, 3 aset menara, 17 aset gelombang serta 1 konfigurasi reaksi. Jumlah musuh reguler, interval, bonus dan empat konfigurasi bos sesuai tabel rancangan. | Referensi valid tidak membuktikan audio terdengar. Slot klip diperiksa terpisah. |
| Play Mode | **82 pemeriksaan lulus** pada simulasi tiga stage. Jeda dipotong 17 kali tanpa perubahan Mana. Pengujian juga mencakup perpindahan stage, pembacaan ulang 9/9 bintang dari JSON, kalah di gelombang 3 tanpa menara, Retry, Pause, 2× dan kembali ke menu. | Simulasi dipercepat 9× melalui skrip uji. Kecepatan yang tersedia bagi pemain adalah 1× dan 2×. |
| Uji komponen | **35 pemeriksaan lulus**. Keenam urutan pasangan, pengulangan elemen, kunci reaksi, pemakaian ulang peluru, transaksi dan kontrol audio diuji. | Sumber audio diuji dengan buffer sementara tanpa suara. Kualitas dan pemutaran klip game tetap perlu diperiksa. |
| Build Windows x64 | **Succeeded**, 0 error dan 510 peringatan shader. Sebanyak 509 terkait Sentis, termasuk 460 dari `ConvGeneric`, dan 1 dari TextMeshPro. Console Editor setelah Play Mode menunjukkan 0 error dan 0 peringatan. | Hasil Console sesi bermain dan laporan kompilasi build dicatat terpisah. Periksa ulang shader pada komputer tujuan. |
| Aplikasi Windows | `Aetherfall.exe` dibuka. Pada Stage 3 terlihat transisi gelombang 1 ke 2, musuh bergerak, menara aktif, bar HP, aura, perubahan skor dan panel pembangunan. | Uji penuh 17 gelombang dilakukan di Editor. Versi Windows masih perlu pengujian akhir setelah audio terpasang. |

| Simulasi | Reguler | Bos | Wisp panggilan | Total dikalahkan | HP akhir | Skor | Bintang |
|---|---:|---:|---:|---:|---:|---:|---:|
| Stage01 | 62 | 1 | 3 | 66 | 20 | 2.215 | 3 |
| Stage02 | 112 | 1 | 4 | 117 | 20 | 3.460 | 3 |
| Stage03 | 200 | 2 | 9 | 211 | 20 | 6.415 | 3 |

**Diagnosis Windows.** Build uji lokal berada di `Builds/UCP3-Check-f2d62a4/Aetherfall.exe`. Judul jendela mengikuti Product Name, yaitu `game ucel`. Saat startup, `Player.log` mencatat kegagalan kueri Direct3D 12 untuk `info queue` dengan kode `0x80004002`. Permainan tetap berjalan pada sesi yang diamati. Jika tampilan bermasalah di komputer tujuan, periksa `Player.log` di folder yang sama dengan berkas progres dan ulangi pengujian pada perangkat tersebut.

### Uji cepat yang dapat diulang

Gunakan progres uji. Berkasnya berada di `Application.persistentDataPath/aetherfall.json`. Dengan pengaturan proyek saat audit, lokasi Windows adalah `%USERPROFILE%\AppData\LocalLow\DefaultCompany\game ucel\aetherfall.json`. Editor dan aplikasi dapat memakai berkas yang sama. Bila perlu menguji reset, tutup game dan salin berkas progres lebih dahulu. Perubahan **Company Name** atau **Product Name** dapat mengubah lokasi simpanan.

| Langkah | Hasil yang diharapkan |
|---|---|
| 1. Buka MainMenu, Guide, Settings, lalu Level Select dengan progres baru. | Guide menampilkan syarat bintang berdasarkan sisa HP Aether Nexus dalam bahasa Indonesia. Tombol **Kembali** menutup panduan. Total bintang 0/9 dan hanya Stage01 yang bisa dimainkan. |
| 2. Masuk Stage01. Bandingkan mulai lebih awal dan menunggu 10 detik pada sesi baru tanpa menara. | Kedua jalur memulai gelombang pertama dengan 200 Mana dan 0 skor. Tombol menghilang setelah gelombang dimulai. |
| 3. Sebelum musuh mati, bangun Frost, naikkan ke Lv.2, coba naikkan lagi, lalu jual. | Mana **200 → 130 → 45**. Biaya berikutnya 130 sehingga transaksi ditolak. Penjualan mengembalikan 109 dan saldo menjadi **154**. |
| 4. Ulangi stage dan jalankan demo dua menara. Coba pertukaran salah satu elemen dengan Storm. | Periksa **SHATTER!**, **SUPERCONDUCT!** atau **OVERLOAD!** sesuai pasangan. Musuh yang masih hidup memperlihatkan bar HP. |
| 5. Klik node, tekan Esc dua kali, buka Settings dari Pause, lalu lanjutkan pada 2×. | Esc pertama menutup panel node, Esc kedua menjeda. Reset Progress tersembunyi saat bermain. Resume mengembalikan kecepatan. |
| 6. Biarkan musuh lolos hingga kalah. Tekan Retry. | Nexus jatuh sekali. HP kembali 20/20, saldo sesuai stage, dan kecepatan 1×. Rekor lama tetap tersimpan. |
| 7. Pada gelombang bos, lewati ambang setengah HP dan selesaikan stage. | Banner mendahului bos. Garis 50% terlihat. Panggilan hanya sekali jika bos bertahan melewati ambang. Tidak ada Mana dari Wisp panggilan. Kemenangan menunggu seluruh musuh selesai. |
| 8. Pilih Next Stage, lalu kembali ke daftar stage. Tutup dan buka lagi aplikasi. | Stage yang dibuka, bintang dan rekor tetap ada. Kemenangan di Stage03 tidak menampilkan Next Stage. |
| 9. Pada progres uji di MainMenu, pilih Reset Progress. Batalkan dahulu lalu ulangi dengan konfirmasi. | Batal tidak mengubah data. Konfirmasi mengembalikan progres ke Stage01 dan 0/9 sambil mempertahankan preferensi audio dan layar. |
| 10. Ulangi alur utama dari folder build pada komputer Windows tujuan. | Periksa klik, keyboard, resolusi, audio, fullscreen, jeda, Retry dan Quit. Tidak ada objek merah muda, label terpotong, atau error yang menghentikan sesi. |

### Membuat build untuk dikumpulkan

1. Pastikan scene tersimpan, Console bebas error kompilasi dan AudioManager sudah berisi klip. Versi audit memakai **Input System 1.20.0**, **uGUI 2.6.0** dan TMP Essentials. Berkas scene sudah termasuk dalam repositori.
2. Pilih **File → Build Profiles → Windows**, arsitektur **x86_64**. Periksa daftar scene aktif secara berurutan **MainMenu → LevelSelect → Stage01 → Stage02 → Stage03**. MainMenu harus berada di indeks 0. Hindari memasukkan SampleScene.
3. Gunakan build tanpa **Development Build** untuk pengumpulan. Pilih folder baru, misalnya `Builds/Windows/Aetherfall.exe`. Jalankan aplikasi yang dihasilkan dan ulangi uji cepat. [SceneController.SetFullscreen](Assets/_Project/Scripts/Core/SceneController.cs#L19) hanya mengubah mode layar di luar Editor. Uji juga tombol Quit di aplikasi Windows.
4. Distribusikan satu folder lengkap berisi `Aetherfall.exe`, `Aetherfall_Data`, `UnityPlayer.dll`, `MonoBleedingEdge` dan dependensi lain yang dihasilkan Unity. Keluarkan folder `*_BackUpThisFolder_ButDontShipItWithYourGame` dari arsip distribusi. Ekstrak salinan arsip ke lokasi baru dan coba jalankan.
5. Folder `Builds/` diabaikan oleh [Git](.gitignore). Saat mengumpulkan, sertakan juga tautan atau berkas game yang dapat dimainkan. Audit ini belum mencakup publikasi atau pengumpulan ke MyKlass.

## Pengumpulan UCP 3

Rujukan penilaian adalah **Panduan UCP akhir Game Development 2026-2027.docx**, bagian Aturan Umum, Aturan Pengumpulan dan Kriteria Penilaian. UCP 3 berbobot **45%** dari nilai mata kuliah. Game ini memakai Unity 3D, satu pemain dan waktu nyata. Tujuan, tantangan, mekanik inti dan kondisi akhir dapat diperagakan dalam satu sesi. Panduan tidak memberi bobot pada kualitas artistik.

| Kriteria | Bobot maksimum | Persiapan |
|---|---:|---|
| Running, kelompok | 15 | Tunjukkan aplikasi Windows dapat dibuka dan dimainkan. Uji dari folder distribusi lengkap. |
| Kelengkapan, kelompok | 20 | Peragakan awal, akhir, seluruh materi yang dipilih, pergantian musik dan kontrol volume. |
| Kompleksitas, kelompok | 30 | Jelaskan masalah yang ditangani tiap pola. Contohkan penggunaan ulang peluru dan penentuan pasangan reaksi. Panjang skrip tidak menjadi ukuran. |
| Pemahaman, individu | 35 | Setiap anggota menjelaskan alur kode, komponen, alasan, serta konsekuensi satu perubahan sambil membuka metode yang relevan. |

**Daftar periksa kelompok**

- [ ] Cocokkan nama GitHub/laporan dengan **nama kelompok resmi**. Nama repositori saat audit adalah `project-game-ucel`. Kesesuaian nama kelompok belum dapat dipastikan. Panduan menyatakan salah nama membuat pengumpulan belum sah.
- [ ] Gunakan satu GitHub/laporan resmi untuk kelompok. Siapkan laporan dan pastikan kode sumber dapat diakses melalui GitHub atau laporan. Dua atau lebih GitHub/laporan dengan format nama kelompok membuat semuanya belum sah.
- [ ] Publikasikan game desktop yang sudah diuji. Sertakan GitHub/laporan beserta tautan atau berkas game di **MyKlass**. Periksa akses tautan dari akun penerima yang berwenang.
- [ ] Daftar dan ikuti interview hari Rabu. Aturan umum meminta pengumpulan paling lambat Minggu sebelumnya pukul 24.00 WIB. Untuk interview **Rabu, 30 Desember 2026**, batas khusus sekaligus tenggat paling akhir adalah **Minggu, 27 Desember 2026 pukul 18.00 WIB**. Panduan menetapkan nilai 0 jika melewati batas akhir.
