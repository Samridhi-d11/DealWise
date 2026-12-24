-- Hubble's gift card discounts, read on 24 December 2026 from each store's page at https://www.myhubble.money/gift-cards.
-- Run in batch mode without --force after gift-cards.sql.
-- Only cards with a discount that work online are here: DealWise compares online prices, so store-only cards are left out.
-- Rates change often. Recheck the pages before extending valid_until.
-- A new store's website_url is its Hubble page until the store's own address is added.
SET @ready = DATABASE() = 'dealwise_dev' AND @@port = 3306
    AND EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE '%\_AddOffers');
SELECT (SELECT 1 UNION ALL SELECT 2 WHERE NOT @ready) AS verified_target;

CREATE TEMPORARY TABLE hubble_cards AS
    SELECT 'ADVENTRA_SPORTS' AS store_code, 'Adventra Sports' AS store_name, 'adventra-sports' AS page, 10 AS percent, 1000 AS smallest, 5000 AS largest
    UNION ALL SELECT 'AIR_INDIA', 'Air India', 'air-india', 5.5, 2000, 200000
    UNION ALL SELECT 'AJIO', 'AJIO', 'ajio', 6.5, 50, 10000
    UNION ALL SELECT 'AJIO_LUXE', 'AJIO LUXE', 'ajio-luxe', 6.5, 2000, 10000
    UNION ALL SELECT 'AMAZON_PRIME', 'Amazon Prime', 'amazon-prime', 15, 599, 1499
    UNION ALL SELECT 'APOLLO', 'Apollo', 'apollo', 10, 250, 5000
    UNION ALL SELECT 'APOLLO_DIAGNOSTICS', 'Apollo Diagnostics', 'apollo-diagnostics', 13, 1000, 1000
    UNION ALL SELECT 'APPLE_PREMIUM_RESELLER', 'Apple Premium Reseller', 'apple-premium-reseller', 3, 1000, 10000
    UNION ALL SELECT 'ARCHIES', 'Archies', 'archies', 13, 100, 5000
    UNION ALL SELECT 'ASSEMBLY', 'Assembly', 'assembly', 10, 500, 10000
    UNION ALL SELECT 'AURIC', 'Auric', 'auric', 20, 250, 500
    UNION ALL SELECT 'AURICEL', 'Auricel', 'auricel', 20, 500, 3000
    UNION ALL SELECT 'AXORA_LIFE', 'Axora Life', 'axora-life', 7, 100, 10000
    UNION ALL SELECT 'BAGLINE', 'Bagline', 'bagline', 12, 500, 3000
    UNION ALL SELECT 'BAKINGO', 'Bakingo', 'bakingo', 10, 500, 1000
    UNION ALL SELECT 'BB_NOW', 'BB Now', 'bb-now', 3, 100, 10000
    UNION ALL SELECT 'BEAR_HOUSE', 'Bear House', 'bear-house', 7, 500, 20000
    UNION ALL SELECT 'BEHROUZ_BIRYANI', 'Behrouz Biryani', 'behrouz-biryani', 7, 500, 2000
    UNION ALL SELECT 'BEYOUNG', 'Beyoung', 'beyoung', 13, 100, 10000
    UNION ALL SELECT 'BGMI_UC_OFFICIAL', 'BGMI UC OFFICIAL', 'bgmi-uc-official', 10, 15, 7500
    UNION ALL SELECT 'BGMI_UNIPIN', 'BGMI UniPin', 'bgmi-unipin', 5, 75, 2500
    UNION ALL SELECT 'BIGBASKET', 'BigBasket', 'bigbasket', 3, 100, 10000
    UNION ALL SELECT 'BIRKENSTOCK', 'Birkenstock', 'birkenstock', 10, 1000, 20000
    UNION ALL SELECT 'BLACK_PLUS_DECKER', 'Black plus Decker', 'black-plus-decker', 4, 1000, 2000
    UNION ALL SELECT 'BLAUPUNKT', 'Blaupunkt', 'blaupunkt', 8, 500, 2000
    UNION ALL SELECT 'BLINKIT', 'Blinkit', 'blinkit', 2, 500, 10000
    UNION ALL SELECT 'BLISSCLUB', 'Blissclub', 'blissclub', 10, 1000, 5000
    UNION ALL SELECT 'BLOSSOMS_EXTRACTS', 'Blossoms & extracts', 'blossoms-extracts', 12, 500, 1000
    UNION ALL SELECT 'BLUE_TOKAI', 'Blue Tokai', 'blue-tokai', 10, 100, 2000
    UNION ALL SELECT 'BOAT', 'Boat', 'boat', 6, 500, 5000
    UNION ALL SELECT 'BODITIVE', 'Boditive', 'boditive', 10, 250, 10000
    UNION ALL SELECT 'BOOKMYSHOW', 'BookMyShow', 'bookmyshow', 2, 100, 1000
    UNION ALL SELECT 'BUYWITHEMI', 'BuyWithEMI', 'buywithemi', 2, 250, 10000
    UNION ALL SELECT 'CAHOOT', 'Cahoot', 'cahoot', 8, 500, 2000
    UNION ALL SELECT 'CANDERE_DIAMOND_JEWELLERY', 'Candere Diamond Jewellery', 'candere-diamond-jewellery', 1, 500, 5000
    UNION ALL SELECT 'CANDERE_GOLD_COIN', 'Candere Gold Coin', 'candere-gold-coin', 0.2, 500, 5000
    UNION ALL SELECT 'CANDERE_GOLD_JEWELLERY', 'Candere Gold Jewellery', 'candere-gold-jewellery', 0.5, 500, 5000
    UNION ALL SELECT 'CARATLANE', 'CaratLane', 'caratlane', 1.5, 500, 50000
    UNION ALL SELECT 'CELLO', 'Cello', 'cello', 8, 100, 10000
    UNION ALL SELECT 'CGH_EARTH', 'CGH Earth', 'cgh-earth', 11, 10000, 100000
    UNION ALL SELECT 'CINEPOLIS', 'Cinepolis', 'cinepolis', 25, 100, 5000
    UNION ALL SELECT 'CITIZEN_WATCHES', 'Citizen Watches', 'citizen-watches', 10, 5000, 20000
    UNION ALL SELECT 'CLEARTRIP', 'Cleartrip', 'cleartrip', 8, 300, 10000
    UNION ALL SELECT 'CLEARTRIP_HOTEL', 'ClearTrip Hotel', 'cleartrip-hotel', 7.5, 1, 10000
    UNION ALL SELECT 'CLOUD_TAILOR', 'Cloud tailor', 'cloud-tailor', 8, 500, 50000
    UNION ALL SELECT 'COLUMBIA', 'Columbia', 'columbia', 5, 100, 10000
    UNION ALL SELECT 'CORDELIA', 'Cordelia', 'cordelia', 8, 1000, 10000
    UNION ALL SELECT 'COSMUS', 'Cosmus', 'cosmus', 10, 500, 5000
    UNION ALL SELECT 'CROSSWORD', 'Crossword', 'crossword', 3, 250, 2000
    UNION ALL SELECT 'DABBA_AND_CO', 'Dabba & Co', 'dabba-and-co', 10, 500, 2000
    UNION ALL SELECT 'DAILY_OBJECTS', 'Daily Objects', 'daily-objects', 10, 500, 1000
    UNION ALL SELECT 'DANUBE_BUILDMART', 'DANUBE BUILDMART', 'danube-buildmart', 6, 500, 5000
    UNION ALL SELECT 'DECATHLON', 'Decathlon', 'decathlon', 4, 500, 10000
    UNION ALL SELECT 'DISCOVERY', 'Discovery+', 'discovery', 12, 499, 499
    UNION ALL SELECT 'DISTRICT', 'District', 'district', 4, 100, 10000
    UNION ALL SELECT 'DISTRICT_PASS', 'District Pass', 'district-pass', 7.5, 999, 999
    UNION ALL SELECT 'DOMINOS', 'Dominos', 'dominos', 16, 100, 10000
    UNION ALL SELECT 'DONATEKART', 'Donatekart', 'donatekart', 3, 500, 1000
    UNION ALL SELECT 'DOODHVALE', 'Doodhvale', 'doodhvale', 13, 500, 500
    UNION ALL SELECT 'DPAULS', 'Dpauls', 'dpauls', 6, 1000, 10000
    UNION ALL SELECT 'DUROFLEX', 'Duroflex', 'duroflex', 9, 1000, 10000
    UNION ALL SELECT 'EA_SPORTS_FC', 'EA SPORTS FC', 'ea-sports-fc', 2.5, 4750, 4750
    UNION ALL SELECT 'EASEMYTRIP', 'EaseMyTrip', 'easemytrip', 6, 500, 20000
    UNION ALL SELECT 'EASEMYTRIP_HOLIDAY', 'EaseMyTrip Holiday', 'easemytrip-holiday', 11, 500, 50000
    UNION ALL SELECT 'EASEMYTRIP_HOTEL', 'EaseMyTrip Hotel', 'easemytrip-hotel', 9, 500, 100000
    UNION ALL SELECT 'EATSURE', 'EatSure', 'eatsure', 7.5, 500, 2000
    UNION ALL SELECT 'EAZYDINER', 'EazyDiner', 'eazydiner', 15, 245, 2999
    UNION ALL SELECT 'EPIC_ON', 'Epic On', 'epic-on', 3, 59, 499
    UNION ALL SELECT 'ESTELE', 'Estele', 'estele', 10, 500, 2000
    UNION ALL SELECT 'ET_PRIME_SUBSCRIPTION', 'ET Prime Subscription', 'et-prime-subscription', 23, 3199, 4999
    UNION ALL SELECT 'EUPHORIA_GOLD_COIN', 'Euphoria Gold Coin', 'euphoria-gold-coin', 1.5, 100, 10000
    UNION ALL SELECT 'EUPHORIA_SILVER_COIN', 'Euphoria Silver Coin', 'euphoria-silver-coin', 2, 100, 10000
    UNION ALL SELECT 'EXITLAG', 'ExitLag', 'exitlag', 3, 475, 1425
    UNION ALL SELECT 'FAASOS', 'Faasos', 'faasos', 7, 500, 2000
    UNION ALL SELECT 'FAB_HOTELS', 'Fab Hotels', 'fab-hotels', 9, 100, 10000
    UNION ALL SELECT 'FEMMELLA', 'Femmella', 'femmella', 10, 500, 2000
    UNION ALL SELECT 'FERNS_N_PETALS', 'Ferns N Petals', 'ferns-n-petals', 10, 500, 2000
    UNION ALL SELECT 'FINUSMART', 'Finusmart', 'finusmart', 14, 500, 1000
    UNION ALL SELECT 'FIRANGI_BAKE', 'Firangi Bake', 'firangi-bake', 10, 500, 2000
    UNION ALL SELECT 'FIRSTCRY', 'Firstcry', 'firstcry', 6, 100, 10000
    UNION ALL SELECT 'FITPASS', 'FitPass', 'fitpass', 15, 100, 10000
    UNION ALL SELECT 'FLIPKART_KREDITPE', 'Flipkart KreditPe', 'flipkart-kreditpe', 1.25, 50, 10000
    UNION ALL SELECT 'FLIPKART_MUNERO', 'Flipkart Munero', 'flipkart-munero', 1.25, 10, 10000
    UNION ALL SELECT 'FLIXBUS', 'Flixbus', 'flixbus', 7, 500, 2000
    UNION ALL SELECT 'FLOWER_AURA', 'Flower Aura', 'flower-aura', 12, 500, 2000
    UNION ALL SELECT 'FOREVER_NEW', 'Forever New', 'forever-new', 7, 500, 10000
    UNION ALL SELECT 'FOXTALE', 'Foxtale', 'foxtale', 12, 500, 5000
    UNION ALL SELECT 'FREECULTR', 'Freecultr', 'freecultr', 15, 500, 1000
    UNION ALL SELECT 'FRENCH_ACCENT', 'French Accent', 'french-accent', 8, 500, 2000
    UNION ALL SELECT 'FRESHMENU', 'FreshMenu', 'freshmenu', 3, 500, 10000
    UNION ALL SELECT 'FRIDO', 'Frido', 'frido', 8, 500, 5000
    UNION ALL SELECT 'GAANA', 'Gaana', 'gaana', 15, 99, 599
    UNION ALL SELECT 'GIVA', 'Giva', 'giva', 12, 500, 100000
    UNION ALL SELECT 'GIVA_GOLD_VOUCHER', 'Giva Gold Voucher', 'giva-gold-voucher', 4.5, 500, 100000
    UNION ALL SELECT 'GIVA_JEWELLERY_MEN', 'GIVA Jewellery Men', 'giva-jewellery-men', 12.5, 500, 100000
    UNION ALL SELECT 'GIVA_SILVER_COIN', 'Giva Silver Coin', 'giva-silver-coin', 3, 500, 100000
    UNION ALL SELECT 'GOBABY_TRAVEL', 'GoBaby Travel', 'gobaby-travel', 10, 100, 500
    UNION ALL SELECT 'GOIBIBO_HOTEL', 'Goibibo Hotel', 'goibibo-hotel', 12, 250, 100000
    UNION ALL SELECT 'GOOGLE_PLAY', 'Google Play', 'google-play', 3, 10, 10
    UNION ALL SELECT 'HAMMER', 'Hammer', 'hammer', 15, 500, 2000
    UNION ALL SELECT 'HAUTE_SAUCE', 'Haute Sauce', 'haute-sauce', 8, 500, 2000
    UNION ALL SELECT 'HEALTHIANS', 'Healthians', 'healthians', 15, 250, 5000
    UNION ALL SELECT 'HEALTHKART', 'HealthKart', 'healthkart', 4, 1000, 5000
    UNION ALL SELECT 'HEALTHKART_PREMIUM_MEMBERSHIP', 'HealthKart Premium Membership', 'healthkart-premium-membership', 90, 499, 499
    UNION ALL SELECT 'HIDESIGN', 'Hidesign', 'hidesign', 5, 100, 15000
    UNION ALL SELECT 'HOICHOI', 'Hoichoi', 'hoichoi', 17, 999, 999
    UNION ALL SELECT 'HONEST_BOWL', 'Honest Bowl', 'honest-bowl', 10, 500, 2000
    UNION ALL SELECT 'HOORA', 'Hoora', 'hoora', 14, 500, 2000
    UNION ALL SELECT 'HOPINTOWN_PLUS', 'HopInTown Plus', 'hopintown-plus', 7, 999, 999
    UNION ALL SELECT 'IGP', 'IGP', 'igp', 13, 500, 2000
    UNION ALL SELECT 'IKEA', 'IKEA', 'ikea', 6, 1000, 10000
    UNION ALL SELECT 'IMAGINE_APPLE_PREMIUM', 'Imagine Apple Premium', 'imagine-apple-premium', 2, 500, 75000
    UNION ALL SELECT 'INSTAFAB_PLUS', 'Instafab Plus', 'instafab-plus', 8, 500, 2000
    UNION ALL SELECT 'IXIGO', 'Ixigo', 'ixigo', 5, 1000, 2000
    UNION ALL SELECT 'IXIGO_HOTELS', 'Ixigo Hotels', 'ixigo-hotels', 11, 1500, 2500
    UNION ALL SELECT 'JIO_MART', 'Jio Mart', 'jio-mart', 1, 250, 2000
    UNION ALL SELECT 'JIO_STARTER_PACK', 'Jio Starter Pack', 'jio-starter-pack', 9, 349, 349
    UNION ALL SELECT 'JIOHOTSTAR', 'JioHotstar', 'jiohotstar', 7.5, 499, 2199
    UNION ALL SELECT 'JOCKEY', 'Jockey', 'jockey', 12, 250, 50000
    UNION ALL SELECT 'JUST_LIL_THINGS', 'Just Lil Things', 'just-lil-things', 22, 1000, 1000
    UNION ALL SELECT 'KALKI', 'Kalki', 'kalki', 11, 500, 5000
    UNION ALL SELECT 'KETAN_DIAMONDS_DIAMOND_ONLY', 'Ketan Diamonds Diamond Only', 'ketan-diamonds-diamond-only', 4, 100, 10000
    UNION ALL SELECT 'KETAN_DIAMONDS_GOLD_JEWELLERY', 'Ketan Diamonds Gold Jewellery', 'ketan-diamonds-gold-jewellery', 1, 100, 10000
    UNION ALL SELECT 'KFC', 'KFC', 'kfc', 6, 500, 2000
    UNION ALL SELECT 'KIMIRICA', 'Kimirica', 'kimirica', 15, 500, 5000
    UNION ALL SELECT 'KLOOK', 'Klook', 'klook', 5, 1000, 5000
    UNION ALL SELECT 'LENSKART', 'Lenskart', 'lenskart', 10, 1000, 10000
    UNION ALL SELECT 'LIBAS', 'Libas', 'libas', 4, 500, 10000
    UNION ALL SELECT 'LIBERTY_ONLINE', 'Liberty Online', 'liberty-online', 7, 500, 5000
    UNION ALL SELECT 'LIONSGATE_PLAY', 'Lionsgate Play', 'lionsgate-play', 13, 449, 999
    UNION ALL SELECT 'LIVE_MINT', 'Live Mint', 'live-mint', 60, 2949, 2949
    UNION ALL SELECT 'LOHONO_STAYS', 'Lohono Stays', 'lohono-stays', 8, 500, 10000
    UNION ALL SELECT 'LUNCH_BOX', 'Lunch Box', 'lunch-box', 7, 500, 2000
    UNION ALL SELECT 'LUZO', 'Luzo', 'luzo', 5, 500, 2000
    UNION ALL SELECT 'MAKEMYTRIP', 'MakeMyTrip', 'makemytrip', 6.25, 250, 100000
    UNION ALL SELECT 'MAKEMYTRIP_BUS', 'MakeMyTrip Bus', 'makemytrip-bus', 7, 250, 1000
    UNION ALL SELECT 'MAKEMYTRIP_HOLIDAYS', 'MakeMyTrip Holidays', 'makemytrip-holidays', 11, 500, 100000
    UNION ALL SELECT 'MAKEMYTRIP_HOTEL', 'MakeMyTrip Hotel', 'makemytrip-hotel', 13, 500, 100000
    UNION ALL SELECT 'MAKEMYTRIP_RAIL', 'MakeMyTrip Rail', 'makemytrip-rail', 1, 250, 1000
    UNION ALL SELECT 'MAKHANI_DARBAR', 'Makhani Darbar', 'makhani-darbar', 10, 500, 2000
    UNION ALL SELECT 'MALABAR_DIAMONDS', 'Malabar Diamonds', 'malabar-diamonds', 3.5, 2000, 10000
    UNION ALL SELECT 'MALABAR_GOLD_COIN', 'Malabar Gold Coin', 'malabar-gold-coin', 2, 2000, 10000
    UNION ALL SELECT 'MALABAR_JEWELLERY', 'Malabar Jewellery', 'malabar-jewellery', 2, 2000, 10000
    UNION ALL SELECT 'MAMAEARTH', 'Mamaearth', 'mamaearth', 8, 500, 2000
    UNION ALL SELECT 'MATRIX', 'Matrix', 'matrix', 11, 1000, 1000
    UNION ALL SELECT 'MEDIWHEEL', 'Mediwheel', 'mediwheel', 15, 100, 10000
    UNION ALL SELECT 'MILKBASKET', 'Milkbasket', 'milkbasket', 1, 500, 2000
    UNION ALL SELECT 'MILTON', 'milton', 'milton', 7, 500, 50000
    UNION ALL SELECT 'MINECRAFT_MINECOINS', 'Minecraft Minecoins', 'minecraft-minecoins', 4, 900, 1800
    UNION ALL SELECT 'MOKOBARA', 'Mokobara', 'mokobara', 7, 2500, 30000
    UNION ALL SELECT 'MUSCLE_BLAZE', 'Muscle Blaze', 'muscle-blaze', 11, 1000, 5000
    UNION ALL SELECT 'MUTHOOT_GOLD', 'Muthoot Gold', 'muthoot-gold', 1, 2000, 5000
    UNION ALL SELECT 'MYNTRA', 'Myntra', 'myntra', 2, 10, 10000
    UNION ALL SELECT 'MYNTRA_LUXE', 'Myntra LUXE', 'myntra-luxe', 2, 10, 10
    UNION ALL SELECT 'MYUPCHAR_MEDICINES', 'myUpchar Medicines', 'myupchar-medicines', 2, 500, 5000
    UNION ALL SELECT 'NAT_HABIT', 'Nat Habit', 'nat-habit', 13, 500, 2000
    UNION ALL SELECT 'NATURALS_SALONS', 'Naturals Salons', 'naturals-salons', 16, 4000, 20000
    UNION ALL SELECT 'NEEMANS', 'Neemans', 'neemans', 6, 500, 2000
    UNION ALL SELECT 'NETMEDS', 'Netmeds', 'netmeds', 8, 500, 2000
    UNION ALL SELECT 'NINTENDO', 'Nintendo', 'nintendo', 5, 970, 4850
    UNION ALL SELECT 'NUA_WOMEN', 'Nua Women', 'nua-women', 23, 500, 2000
    UNION ALL SELECT 'NYKAA', 'Nykaa', 'nykaa', 5, 250, 10000
    UNION ALL SELECT 'NYKAA_FASHION', 'Nykaa Fashion', 'nykaa-fashion', 5, 500, 10000
    UNION ALL SELECT 'NYKAA_LUXE', 'Nykaa LUXE', 'nykaa-luxe', 6, 500, 10000
    UNION ALL SELECT 'NYKAA_MAN', 'Nykaa Man', 'nykaa-man', 5, 500, 10000
    UNION ALL SELECT 'OLA', 'OLA', 'ola', 6, 500, 1000
    UNION ALL SELECT 'ORNAZ', 'Ornaz', 'ornaz', 10, 500, 25000
    UNION ALL SELECT 'OVENSTORY', 'Ovenstory', 'ovenstory', 7, 500, 2000
    UNION ALL SELECT 'PEPPERFRY', 'Pepperfry', 'pepperfry', 3, 250, 10000
    UNION ALL SELECT 'PEPPERFRY_LUXURY', 'Pepperfry Luxury', 'pepperfry-luxury', 5.5, 100, 10000
    UNION ALL SELECT 'PHILIPS', 'Philips', 'philips', 6, 500, 5000
    UNION ALL SELECT 'PHOTOJAANIC', 'Photojaanic', 'photojaanic', 15, 500, 5000
    UNION ALL SELECT 'PIZZA_HUT', 'Pizza Hut', 'pizza-hut', 7, 100, 10000
    UNION ALL SELECT 'PLAYO', 'Playo', 'playo', 4.5, 250, 5000
    UNION ALL SELECT 'POINTS_FOR_GOOD', 'Points for Good', 'points-for-good', 1, 500, 5000
    UNION ALL SELECT 'PORTER', 'Porter', 'porter', 6, 1000, 10000
    UNION ALL SELECT 'POWERSUTRA', 'Powersutra', 'powersutra', 12, 1000, 2000
    UNION ALL SELECT 'PRESTIGE', 'Prestige', 'prestige', 10, 100, 10000
    UNION ALL SELECT 'PRONTO', 'Pronto', 'pronto', 11, 500, 2000
    UNION ALL SELECT 'PVR', 'PVR', 'pvr', 18, 100, 10000
    UNION ALL SELECT 'RAINBOW_SIX_MOBILE', 'Rainbow Six Mobile', 'rainbow-six-mobile', 8, 295, 1199
    UNION ALL SELECT 'RANGRITI', 'Rangriti', 'rangriti', 6, 500, 5000
    UNION ALL SELECT 'RARE_RABBIT', 'Rare Rabbit', 'rare-rabbit', 8, 250, 10000
    UNION ALL SELECT 'RAY_BAN', 'Ray-Ban', 'ray-ban', 8, 500, 10000
    UNION ALL SELECT 'REDBUS', 'Redbus', 'redbus', 2.5, 500, 1000
    UNION ALL SELECT 'RESONATE', 'Resonate', 'resonate', 9, 500, 5000
    UNION ALL SELECT 'SAMSONITE', 'Samsonite', 'samsonite', 6, 500, 500
    UNION ALL SELECT 'SHELL_FUEL', 'Shell Fuel', 'shell-fuel', 1.5, 100, 2000
    UNION ALL SELECT 'SHEMAROOME', 'ShemarooMe', 'shemaroome', 35, 299, 699
    UNION ALL SELECT 'SHIV_NARESH', 'Shiv Naresh', 'shiv-naresh', 4.5, 1000, 2000
    UNION ALL SELECT 'SHIVA_ORGANIC', 'Shiva Organic', 'shiva-organic', 19, 500, 1000
    UNION ALL SELECT 'SHOPY_VISION', 'Shopy Vision', 'shopy-vision', 3, 500, 5000
    UNION ALL SELECT 'SKULLCANDY', 'Skullcandy', 'skullcandy', 9, 100, 10000
    UNION ALL SELECT 'SMILE_FOUNDATION', 'Smile Foundation', 'smile-foundation', 12, 100, 10000
    UNION ALL SELECT 'SNITCH', 'Snitch', 'snitch', 13, 500, 50000
    UNION ALL SELECT 'SOLARA', 'Solara', 'solara', 5.5, 1000, 10000
    UNION ALL SELECT 'SONYLIV', 'SonyLiv', 'sonyliv', 20, 299, 999
    UNION ALL SELECT 'SOULFLOWER', 'Soulflower', 'soulflower', 14.5, 500, 10000
    UNION ALL SELECT 'SPEEDO', 'Speedo', 'speedo', 12, 500, 50000
    UNION ALL SELECT 'SPOTIFY_PREMIUM', 'Spotify Premium', 'spotify-premium', 64, 139, 139
    UNION ALL SELECT 'SRI_JAGDAMBA_PEARLS', 'Sri Jagdamba Pearls', 'sri-jagdamba-pearls', 15, 1000, 10000
    UNION ALL SELECT 'STARBUCKS', 'Starbucks', 'starbucks', 9, 500, 2000
    UNION ALL SELECT 'STEAM_WALLET', 'Steam wallet', 'steam-wallet', 4, 175, 500
    UNION ALL SELECT 'STERLING_HOLIDAY_RESORTS', 'Sterling Holiday Resorts', 'sterling-holiday-resorts', 10, 1000, 50000
    UNION ALL SELECT 'SUPERBOTTOMS', 'Superbottoms', 'superbottoms', 7, 500, 1000
    UNION ALL SELECT 'SWEET_TRUTH', 'Sweet Truth', 'sweet-truth', 7, 500, 2000
    UNION ALL SELECT 'SWIGGY', 'Swiggy', 'swiggy', 3, 100, 10000
    UNION ALL SELECT 'SWIGGY_INSTAMART', 'Swiggy Instamart', 'swiggy-instamart', 3, 100, 10000
    UNION ALL SELECT 'SWIGGY_ONE', 'Swiggy One', 'swiggy-one', 77.9, 449, 449
    UNION ALL SELECT 'TATA_CLIQ', 'Tata Cliq', 'tata-cliq', 9, 500, 10000
    UNION ALL SELECT 'TATA_CLIQ_LUXURY', 'Tata Cliq Luxury', 'tata-cliq-luxury', 10, 500, 10000
    UNION ALL SELECT 'TATTVA_SPA', 'Tattva Spa', 'tattva-spa', 15, 100, 10000
    UNION ALL SELECT 'TEGO', 'TEGO', 'tego', 11, 1000, 2000
    UNION ALL SELECT 'THALAIVA_BIRYANI', 'Thalaiva Biryani', 'thalaiva-biryani', 10, 500, 2000
    UNION ALL SELECT 'THE_BIRYANI_LIFE', 'The Biryani Life', 'the-biryani-life', 10, 500, 2000
    UNION ALL SELECT 'THE_BODY_SHOP', 'The Body Shop', 'the-body-shop', 4, 500, 7500
    UNION ALL SELECT 'THE_COLLECTIVE', 'The Collective', 'the-collective', 2.5, 500, 100000
    UNION ALL SELECT 'THE_GOOD_BOWL', 'The Good Bowl', 'the-good-bowl', 7, 500, 2000
    UNION ALL SELECT 'THE_MAN_COMPANY', 'The Man Company', 'the-man-company', 6, 500, 2000
    UNION ALL SELECT 'THINGS2DO', 'Things2Do', 'things2do', 3, 500, 5000
    UNION ALL SELECT 'THINSANE_PIZZA', 'Thinsane Pizza', 'thinsane-pizza', 10, 500, 2000
    UNION ALL SELECT 'THIRD_WAVE_COFFEE', 'Third Wave Coffee', 'third-wave-coffee', 8, 500, 5000
    UNION ALL SELECT 'TIMES_PRIME_LITE', 'Times Prime Lite', 'times-prime-lite', 50, 1499, 3999
    UNION ALL SELECT 'TIMES_PRIME_POWER', 'Times Prime Power', 'times-prime-power', 46, 2499, 2499
    UNION ALL SELECT 'TIMES_PRIME_PRIVE', 'Times Prime Prive', 'times-prime-prive', 41, 3999, 3999
    UNION ALL SELECT 'TINDER', 'Tinder', 'tinder', 5, 420, 999
    UNION ALL SELECT 'TIRA', 'Tira', 'tira', 6, 500, 50000
    UNION ALL SELECT 'TRIPXOXO', 'tripXOXO', 'tripxoxo', 5, 250, 10000
    UNION ALL SELECT 'TYPSY_BEAUTY', 'Typsy Beauty', 'typsy-beauty', 14, 500, 2000
    UNION ALL SELECT 'UBER', 'Uber', 'uber', 4, 50, 20000
    UNION ALL SELECT 'UNIPIN', 'UniPin', 'unipin', 5, 75, 7500
    UNION ALL SELECT 'URBAN_LADDER', 'Urban Ladder', 'urban-ladder', 4, 1000, 10000
    UNION ALL SELECT 'URBAN_SPACE', 'Urban Space', 'urban-space', 7, 500, 5000
    UNION ALL SELECT 'VALORANT', 'Valorant', 'valorant', 4, 485, 9700
    UNION ALL SELECT 'VAYA', 'Vaya', 'vaya', 15, 500, 5000
    UNION ALL SELECT 'VERIDICUS', 'Veridicus', 'veridicus', 16, 250, 500
    UNION ALL SELECT 'VITAMIN_HAAT', 'Vitamin Haat', 'vitamin-haat', 10, 500, 1000
    UNION ALL SELECT 'VROTT', 'VROTT', 'vrott', 30, 499, 499
    UNION ALL SELECT 'WAKEFIT', 'Wakefit', 'wakefit', 3, 500, 50000
    UNION ALL SELECT 'WELLBEING_NUTRITION', 'Wellbeing Nutrition', 'wellbeing-nutrition', 12, 500, 5000
    UNION ALL SELECT 'WENDYS', 'Wendy''s', 'wendys', 7, 500, 2000
    UNION ALL SELECT 'WHAT_S_UP_WELLNESS', 'What''s Up Wellness', 'what-s-up-wellness', 10, 100, 10000
    UNION ALL SELECT 'WONDERCHEF', 'Wonderchef', 'wonderchef', 10, 500, 10000
    UNION ALL SELECT 'XFUSED', 'Xfused', 'xfused', 7, 300, 600
    UNION ALL SELECT 'YATRA', 'Yatra', 'yatra', 5, 500, 5000
    UNION ALL SELECT 'YATRA_HOTELS_AND_HOLIDAYS', 'Yatra Hotels & Holidays', 'yatra-hotels-and-holidays', 10, 1000, 75000
    UNION ALL SELECT 'ZEE5', 'ZEE5', 'zee5', 17, 199, 1499
    UNION ALL SELECT 'ZEE5_FIFA_WC', 'Zee5 FIFA WC', 'zee5-fifa-wc', 20, 199, 1699
    UNION ALL SELECT 'ZEE5_REGIONAL', 'ZEE5 Regional', 'zee5-regional', 16, 699, 699
    UNION ALL SELECT 'ZEPTO', 'Zepto', 'zepto', 1, 100, 10000
    UNION ALL SELECT 'ZOMATO', 'Zomato', 'zomato', 2, 1000, 5000
    UNION ALL SELECT 'ZOMATO_GOLD_MEMBERSHIP', 'Zomato Gold Membership', 'zomato-gold-membership', 87.5, 199, 199
    UNION ALL SELECT 'ZOOM_CAR', 'Zoom Car', 'zoom-car', 6.5, 500, 5000;

START TRANSACTION;
INSERT INTO merchants (code, name, website_url, is_active, created_at)
SELECT store_code, store_name, CONCAT('https://www.myhubble.money/gift-cards/', page), 1, UTC_TIMESTAMP(6)
FROM hubble_cards
ON DUPLICATE KEY UPDATE merchants.id = merchants.id;

-- The rates read on 23 December end where these begin, so no store shows two Hubble rates.
UPDATE voucher_offers SET valid_until = '2026-12-24', updated_at = UTC_TIMESTAMP(6)
WHERE seller = 'Hubble' AND valid_from < '2026-12-24' AND valid_until > '2026-12-24';

INSERT INTO voucher_offers (merchant_id, code, seller, discount_percent, denomination, maximum_face_value,
    allows_coupons, valid_from, valid_until, source_url, verified_at, created_at)
SELECT m.id, CONCAT('HUBBLE_', c.store_code), 'Hubble', c.percent, c.smallest, c.largest, 0,
    '2026-12-24', '2027-01-24', CONCAT('https://www.myhubble.money/gift-cards/', c.page), '2026-12-24', UTC_TIMESTAMP(6)
FROM hubble_cards c JOIN merchants m ON m.code = c.store_code
ON DUPLICATE KEY UPDATE voucher_offers.id = voucher_offers.id;
COMMIT;
DROP TEMPORARY TABLE hubble_cards;
SELECT COUNT(*) AS hubble_offers FROM voucher_offers WHERE seller = 'Hubble' AND valid_from = '2026-12-24';
