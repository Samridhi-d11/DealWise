-- GyFTR's gift card discounts, read on 24 December 2026 from each store's page at https://www.gyftr.com.
-- Run in batch mode without --force after hubble-gift-cards.sql.
-- These rates are open to everyone. GyFTR's separate HDFC shop (/instantvouchers) has higher rates for HDFC cards only, so it is left out.
-- Only cards that work online are here. Where the rate differs by card value, the lowest is used.
-- Rates change often. Recheck the pages before extending valid_until.
-- A new store's website_url is its GyFTR page until the store's own address is added.
SET @ready = DATABASE() = 'dealwise_dev' AND @@port = 3306
    AND EXISTS (SELECT 1 FROM __EFMigrationsHistory WHERE MigrationId LIKE '%\_AddOffers');
SELECT (SELECT 1 UNION ALL SELECT 2 WHERE NOT @ready) AS verified_target;

CREATE TEMPORARY TABLE gyftr_cards AS
    SELECT 'ABHIBUS_BY_IXIGO' AS store_code, 'Abhibus by ixigo' AS store_name, 'abhibus-by-ixigo' AS page, 8 AS percent, 500 AS smallest, 2500 AS largest
    UNION ALL SELECT 'ADVENTRA_SPORTS', 'Adventra', 'adventra', 15, 1000, 5000
    UNION ALL SELECT 'AFFINITY_LUZO_GIFT_CARD', 'Affinity (Luzo)', 'affinity-luzo-gift-card', 10, 250, 10000
    UNION ALL SELECT 'AIR_INDIA', 'Air India', 'air-india', 6, 1000, 10000
    UNION ALL SELECT 'AJIO', 'AJIO', 'ajio', 5, 500, 5000
    UNION ALL SELECT 'AJIO_LUXE', 'Ajio Luxe', 'ajio-luxe', 3, 2000, 10000
    UNION ALL SELECT 'AMAZON', 'Amazon Shopping Voucher', 'amazon-shopping-voucher', 1.75, 250, 10000
    UNION ALL SELECT 'AMAZON_FRESH', 'Amazon Fresh', 'amazon-fresh', 1.5, 500, 2000
    UNION ALL SELECT 'APOLLO_PHARMACY', 'Apollo Pharmacy', 'apollo-pharmacy', 11, 100, 5000
    UNION ALL SELECT 'ARCHIES', 'Archies Gallery', 'archies-gallery', 15, 100, 5000
    UNION ALL SELECT 'ASSEMBLY', 'Assembly', 'assembly', 14, 100, 5000
    UNION ALL SELECT 'BAKINGO', 'Bakingo', 'bakingo', 20, 250, 1000
    UNION ALL SELECT 'BARE_ANATOMY', 'Bare Anatomy', 'bare-anatomy', 20, 250, 1000
    UNION ALL SELECT 'BBLUNT_LUZO_GIFT_CARD', 'Bblunt (Luzo)', 'bblunt-luzo-gift-card', 10, 250, 10000
    UNION ALL SELECT 'BEHROUZ_BIRYANI', 'Behrouz Biryani', 'behrouz-biryani', 10, 250, 2000
    UNION ALL SELECT 'BEYOUNG', 'Beyoung', 'beyoung', 23, 500, 2000
    UNION ALL SELECT 'BIBA', 'BIBA', 'biba', 8, 250, 5000
    UNION ALL SELECT 'BIGBASKET', 'BigBasket', 'bigbasket', 3, 250, 2000
    UNION ALL SELECT 'BLINKIT', 'Blinkit', 'blinkit-gift-card', 2.5, 500, 5000
    UNION ALL SELECT 'BLISSCLUB', 'Blissclub', 'blissclub', 17, 50, 5000
    UNION ALL SELECT 'BOSE', 'Bose', 'bose', 4, 500, 10000
    UNION ALL SELECT 'BOUNCE_LUZO_GIFT_CARD', 'Bounce (Luzo)', 'bounce-luzo-gift-card', 10, 250, 10000
    UNION ALL SELECT 'BUBBLES_LUZO_GIFT_CARD', 'Bubbles (Luzo)', 'bubbles-luzo-gift-card', 10, 250, 10000
    UNION ALL SELECT 'CAHOOT', 'CAHOOT', 'cahoot', 12, 500, 2000
    UNION ALL SELECT 'CAMPUS', 'Campus', 'campus', 14, 500, 2000
    UNION ALL SELECT 'CANDERE_DIAMOND_JEWELLERY', 'Candere Diamond Jewellery', 'candere-diamond-jewellery', 7, 500, 5000
    UNION ALL SELECT 'CANDERE_GOLD_COIN', 'Candere Gold Coin', 'candere-gold-coin', 2, 500, 5000
    UNION ALL SELECT 'CANDERE_GOLD_JEWELLERY', 'Candere Gold Jewellery', 'candere-gold-jewellery', 3, 500, 5000
    UNION ALL SELECT 'CELLO', 'Cello', 'cello', 13, 500, 5000
    UNION ALL SELECT 'CHEMIST_AT_PLAY', 'Chemist At Play', 'chemist-at-play', 20, 250, 1000
    UNION ALL SELECT 'CINEPOLIS', 'Cinepolis', 'cinepolis', 14, 500, 2000
    UNION ALL SELECT 'CITIZEN_WATCHES', 'Citizen Watches', 'citizen-watches', 15, 500, 10000
    UNION ALL SELECT 'CLAYCO', 'CLAYCO', 'clayco', 22, 500, 2000
    UNION ALL SELECT 'CLEARTRIP', 'Cleartrip', 'cleartrip-generic', 8, 1000, 7500
    UNION ALL SELECT 'CLEARTRIP_HOTEL', 'Cleartrip Hotel', 'cleartrip-hotel', 7, 1000, 10000
    UNION ALL SELECT 'COLUMBIA', 'Columbia Sportswear', 'columbia-sportswear', 5, 500, 10000
    UNION ALL SELECT 'CONFIRMTKT', 'Confirmtkt', 'confirmtkt', 1, 500, 1000
    UNION ALL SELECT 'CORDELIA', 'Cordelia', 'cordelia', 13, 1000, 10000
    UNION ALL SELECT 'CROMA', 'Croma', 'croma', 3, 500, 10000
    UNION ALL SELECT 'CROSSWORD', 'Crossword', 'crossword', 8, 250, 2000
    UNION ALL SELECT 'CUT_AND_STYLE_LUZO_GIFT_CARD', 'Cut & Style (Luzo)', 'cut-and-style-luzo-gift-card', 10, 250, 10000
    UNION ALL SELECT 'DAILY_OBJECTS', 'Daily Objects', 'daily-objects', 13, 250, 5000
    UNION ALL SELECT 'DECATHLON', 'Decathlon', 'decathlon', 4, 500, 5000
    UNION ALL SELECT 'DOMINOS', 'DOMINO''S', 'dominos', 14, 100, 5000
    UNION ALL SELECT 'DUROFLEX', 'DUROFLEX', 'duroflex', 11, 1000, 10000
    UNION ALL SELECT 'EATSURE', 'EatSure', 'eatsure', 10, 250, 2000
    UNION ALL SELECT 'ELIVAAS', 'Elivaas', 'elivaas', 13, 1000, 10000
    UNION ALL SELECT 'ENRICH_LUZO_GIFT_CARD', 'Enrich (Luzo)', 'enrich-luzo-gift-card', 9, 250, 10000
    UNION ALL SELECT 'ESTELE', 'Estele', 'estele', 12, 250, 5000
    UNION ALL SELECT 'EUPHORIA_GOLD_COIN', 'Euphoria Jewellery Gold Coin', 'euphoria-jewellery-gold-coin', 4, 250, 10000
    UNION ALL SELECT 'EUPHORIA_SILVER_COIN', 'Euphoria Jewellery Silver Coin', 'euphoria-jewellery-silver-coin', 3.5, 250, 10000
    UNION ALL SELECT 'FAASOS', 'Faasos', 'faasos', 10, 500, 2000
    UNION ALL SELECT 'FAB_HOTELS', 'Fab Hotels', 'fab-hotels', 10, 500, 5000
    UNION ALL SELECT 'FEMMELLA', 'Femmella', 'femmella', 14, 500, 2000
    UNION ALL SELECT 'FERNS_N_PETALS', 'Ferns N Petals', 'ferns-n-petals', 13, 500, 2000
    UNION ALL SELECT 'FIRSTCRY', 'FirstCry', 'firstcry', 6.5, 500, 10000
    UNION ALL SELECT 'FITPASS', 'Fitpass', 'fitpass', 15, 500, 2000
    UNION ALL SELECT 'FLIPKART', 'Flipkart', 'flipkart', 1.5, 250, 10000
    UNION ALL SELECT 'FLOWER_AURA', 'Flower Aura', 'flower-aura', 20, 250, 2000
    UNION ALL SELECT 'FOXTALE', 'Foxtale', 'foxtale', 20, 250, 5000
    UNION ALL SELECT 'FREECULTR', 'Freecultr', 'freecultr', 20, 500, 1000
    UNION ALL SELECT 'FRIDO', 'FRIDO', 'frido', 14, 500, 5000
    UNION ALL SELECT 'FUTURE_WORLD', 'FUTURE WORLD - APPLE RESELLER', 'future-world', 3, 100, 50000
    UNION ALL SELECT 'GIVA_GOLD_JEWELLERY', 'Giva-Gold Jewellery', 'giva-gold-jewellery', 4.5, 500, 10000
    UNION ALL SELECT 'GIVA_SILVER_JEWELLERY', 'Giva Silver Jewellery', 'giva-silver-jewellery', 13, 500, 10000
    UNION ALL SELECT 'HAMMER', 'Hammer', 'hammer', 25, 250, 2000
    UNION ALL SELECT 'HEALTHIANS', 'Healthians', 'healthians', 15, 250, 1000
    UNION ALL SELECT 'HEALTHKART', 'HealthKart', 'healthkart', 7, 1000, 5000
    UNION ALL SELECT 'HIDESIGN', 'Hidesign', 'hidesign', 6, 250, 5000
    UNION ALL SELECT 'HINDUSTAN_TIMES_PREMIUM', 'Hindustan Times Premium', 'hindustan-times-premium', 40, 1199, 1199
    UNION ALL SELECT 'HOME_CENTRE_ONLINE', 'Home Centre Online', 'home-centre-online', 8, 1000, 10000
    UNION ALL SELECT 'HOORA', 'Hoora', 'hoora', 16, 250, 2000
    UNION ALL SELECT 'HUNKEMOLLER_LUXE_GIFT_CARD', 'Hunkemoller Luxe', 'hunkemoller--luxe-gift-card', 10, 1000, 10000
    UNION ALL SELECT 'IGP', 'IGP', 'igp', 18, 500, 2000
    UNION ALL SELECT 'IKEA', 'Ikea', 'ikea', 6, 1000, 10000
    UNION ALL SELECT 'IXIGO_FLIGHT', 'ixigo Flights & Hotels', 'ixigo-flight', 7, 500, 10000
    UNION ALL SELECT 'IXIGO_HOTELS', 'ixigo Hotels', 'ixigo-hotels', 13, 500, 10000
    UNION ALL SELECT 'IXIGO_TRAIN', 'ixigo Train', 'ixigo-train', 1, 500, 1000
    UNION ALL SELECT 'JAWED_HABIB_LUZO_GIFT_CARD', 'Jawed Habib (Luzo)', 'jawed-habib-luzo-gift-card', 9, 250, 10000
    UNION ALL SELECT 'JCB_LUZO_GIFT_CARD', 'JCB (Luzo)', 'jcb-luzo-gift-card', 9, 250, 10000
    UNION ALL SELECT 'JIO_MART', 'Reliance Jio Mart', 'reliance-jio-mart', 0.5, 250, 1500
    UNION ALL SELECT 'KETAN_DIAMONDS_DIAMOND_ONLY', 'Ketan Diamonds Diamond Only', 'ketan-diamonds-diamond-only', 13, 500, 5000
    UNION ALL SELECT 'KETAN_DIAMONDS_GOLD_COIN', 'Ketan Diamonds Gold Coin', 'ketan-diamonds-gold-coin', 3, 2000, 2000
    UNION ALL SELECT 'KETAN_DIAMONDS_GOLD_JEWELLERY', 'Ketan Diamonds Gold Jewellery', 'ketan-diamonds-gold-jewellery', 8, 5000, 5000
    UNION ALL SELECT 'KFC', 'KFC', 'kfc', 3, 100, 1000
    UNION ALL SELECT 'KIMIRICA', 'Kimirica', 'kimirica', 17, 500, 5000
    UNION ALL SELECT 'KLOOK', 'Klook', 'klook', 8, 1000, 10000
    UNION ALL SELECT 'KOSKII', 'Koskii', 'koskii', 12, 500, 10000
    UNION ALL SELECT 'LAKME_LUZO_GIFT_CARD', 'Lakme (Luzo)', 'lakme-luzo-gift-card', 9, 250, 10000
    UNION ALL SELECT 'LEGO', 'Lego', 'lego', 4, 500, 10000
    UNION ALL SELECT 'LENSKART', 'LENSKART', 'lenskart', 10, 1000, 10000
    UNION ALL SELECT 'LIBAS', 'Libas', 'libas', 8, 500, 10000
    UNION ALL SELECT 'LIBERTY_ONLINE', 'Liberty Online', 'liberty-online', 9, 250, 5000
    UNION ALL SELECT 'LIFESTYLE_ONLINE', 'Lifestyle Online', 'lifestyle-online', 8, 1000, 2000
    UNION ALL SELECT 'LIONSGATE_PLAY', 'Lionsgate Play', 'lions-gate', 23, 449, 999
    UNION ALL SELECT 'LIVE_HINDUSTAN', 'Live Hindustan', 'live-hindustan', 40, 399, 399
    UNION ALL SELECT 'LOHONO_STAYS', 'Lohono Stays', 'lohono-stays', 11, 500, 10000
    UNION ALL SELECT 'LOOKS_LUZO_GIFT_CARD', 'Looks (Luzo)', 'looks-luzo-gift-card', 9, 250, 10000
    UNION ALL SELECT 'LUNCH_BOX', 'Lunch Box', 'lunch-box', 10, 250, 2000
    UNION ALL SELECT 'LUXE_GIFT_CARD_ARMANI_EXCHANGE', 'Armani Exchange Luxe', 'luxe-gift-card-armani-exchange', 10, 1000, 5000
    UNION ALL SELECT 'LUXE_GIFT_CARD_BROOKS_BROTHERS', 'Brooks Brothers Luxe', 'luxe-gift-card-brooks-brothers', 10, 1000, 10000
    UNION ALL SELECT 'LUXE_GIFT_CARD_DIESEL', 'Diesel Luxe', 'luxe-gift-card-diesel', 10, 1000, 10000
    UNION ALL SELECT 'LUXE_GIFT_CARD_GAS', 'GAS Luxe', 'luxe-gift-card-gas', 10, 1000, 10000
    UNION ALL SELECT 'LUXE_GIFT_CARD_HAMLEYS', 'Hamleys Luxe', 'luxe-gift-card-hamleys', 10, 1000, 10000
    UNION ALL SELECT 'LUXE_GIFT_CARD_MOTHERCARE', 'Mothercare Luxe', 'luxe-gift-card-mothercare', 10, 1000, 10000
    UNION ALL SELECT 'LUXE_GIFT_CARD_SATYA_PAUL', 'Satya Paul Luxe', 'luxe-gift-card-satya-paul', 10, 1000, 5000
    UNION ALL SELECT 'LUXE_GIFT_CARD_STEVE_MADDEN', 'Steve Madden Luxe', 'luxe-gift-card-steve-madden', 10, 1000, 10000
    UNION ALL SELECT 'LUXE_GIFT_CARD_SUPERDRY', 'Superdry Luxe', 'luxe-gift-card-superdry', 10, 1000, 10000
    UNION ALL SELECT 'LUZO', 'LUZO - Salons, Spas, Clinics', 'luzo', 15, 250, 10000
    UNION ALL SELECT 'MAKEMYTRIP', 'MakeMyTrip e-Pay', 'makemytrip-e-pay', 7.5, 500, 10000
    UNION ALL SELECT 'MAKEMYTRIP_BUS', 'MakeMyTrip Bus e-Pay', 'makemytrip-bus-e-pay', 7, 500, 10000
    UNION ALL SELECT 'MAKEMYTRIP_CABS_E_PAY', 'MakeMyTrip Cabs e-Pay', 'makemytrip-cabs-e-pay', 7, 500, 10000
    UNION ALL SELECT 'MAKEMYTRIP_HOLIDAYS', 'MakeMyTrip Holiday e-Pay', 'makemytrip-holiday-e-pay', 13.5, 1000, 50000
    UNION ALL SELECT 'MAKEMYTRIP_HOTEL', 'MakeMyTrip Hotel e-Pay', 'makemytrip-hotel-e-pay', 14, 1000, 20000
    UNION ALL SELECT 'MAKEMYTRIP_INTERNATIONAL_E_PAY', 'MakeMyTrip International e-Pay', 'makemytrip-international-e-pay', 6, 500, 10000
    UNION ALL SELECT 'MAKEMYTRIP_RAIL', 'MakeMyTrip Rail e-Pay', 'makemytrip-rail-e-pay', 3, 500, 10000
    UNION ALL SELECT 'MALABAR_DIAMONDS', 'Malabar Diamonds', 'malabar-diamonds', 5.5, 2000, 50000
    UNION ALL SELECT 'MALABAR_GOLD_COIN', 'Malabar Gold Coin', 'malabar-gold-coin', 3, 2000, 10000
    UNION ALL SELECT 'MALABAR_JEWELLERY', 'Malabar Jewellery', 'malabar-jewellery', 4, 2000, 50000
    UNION ALL SELECT 'MAMAEARTH', 'Mamaearth', 'mamaearth', 17, 100, 2000
    UNION ALL SELECT 'MATRIX', 'Matrix', 'matrix', 12, 500, 1000
    UNION ALL SELECT 'MEDIWHEEL', 'Mediwheel', 'mediwheel', 22, 250, 5000
    UNION ALL SELECT 'ME_N_MOMS', 'Me N Moms', 'me-n-moms', 11, 500, 2000
    UNION ALL SELECT 'MILKBASKET', 'Milkbasket', 'milkbasket', 3, 100, 2000
    UNION ALL SELECT 'MMTC_PAMP_GOLD_COIN', 'MMTC- PAMP GOLD COIN', 'mmtc-pamp-gold-coin', 1.25, 1000, 10000
    UNION ALL SELECT 'MMTC_PAMP_SILVER_COIN', 'MMTC- PAMP SILVER COIN', 'mmtc-pamp-silver-coin', 3, 1000, 10000
    UNION ALL SELECT 'MUJI', 'MUJI Luxe', 'muji', 10, 1000, 10000
    UNION ALL SELECT 'MUTHOOT_GOLD', 'Muthoot Gold Voucher', 'muthoot-gold-voucher', 2, 2000, 5000
    UNION ALL SELECT 'MYNTRA', 'Myntra', 'myntra', 3, 500, 10000
    UNION ALL SELECT 'NATURALS_LUZO_GIFT_CARD', 'Naturals (Luzo)', 'naturals-luzo-gift-card', 9, 250, 10000
    UNION ALL SELECT 'NAT_HABIT', 'Nat Habit', 'nat-habit', 22, 500, 2000
    UNION ALL SELECT 'NEEMANS', 'Neemans', 'neemans', 10, 500, 2000
    UNION ALL SELECT 'NESTASIA', 'Nestasia', 'nestasia', 13, 500, 10000
    UNION ALL SELECT 'NETMEDS', 'Netmeds', 'netmeds', 10, 250, 2000
    UNION ALL SELECT 'NOISE', 'Noise', 'noise', 8, 100, 5000
    UNION ALL SELECT 'NUA_WOMEN', 'Nua Woman', 'nua-woman', 27, 500, 2000
    UNION ALL SELECT 'NYKAA', 'Nykaa', 'nykaa', 6.5, 500, 10000
    UNION ALL SELECT 'NYKAA_FASHION', 'Nykaa Fashion', 'nykaa-fashion', 4, 1000, 10000
    UNION ALL SELECT 'NYKAA_MAN', 'Nykaa Man', 'nykaa-man', 4, 1000, 10000
    UNION ALL SELECT 'OLA', 'OLA CABS', 'ola-cabs', 10, 100, 500
    UNION ALL SELECT 'ORGANIC_TATTVA', 'Organic Tattva', 'organic-tattva', 13, 500, 2000
    UNION ALL SELECT 'OVENSTORY', 'Oven Story', 'oven-story', 10, 250, 2000
    UNION ALL SELECT 'PALMONAS', 'Palmonas', 'palmonas', 20, 500, 5000
    UNION ALL SELECT 'PANTALOONS', 'Pantaloons', 'pantaloons', 7, 500, 7500
    UNION ALL SELECT 'PHILIPS', 'Philips', 'philips', 10, 500, 5000
    UNION ALL SELECT 'PIZZA_HUT', 'Pizza Hut', 'pizza-hut', 8.5, 100, 2000
    UNION ALL SELECT 'POINTS_FOR_GOOD', 'Points for Good', 'points-for-good', 3, 100, 500
    UNION ALL SELECT 'PORTER', 'Porter Packers and Movers', 'porter', 11, 1000, 10000
    UNION ALL SELECT 'POTTERY_BARN_LUXE_GIFT_CARD', 'Pottery Barn Luxe', 'pottery-barn--luxe-gift-card', 10, 1000, 5000
    UNION ALL SELECT 'PRESTIGE_GIFTING_DELIGHTS', 'Prestige Gifting Delights', 'prestige-gifting-delights', 13, 100, 5000
    UNION ALL SELECT 'PRONTO', 'Pronto', 'pronto', 18, 100, 2000
    UNION ALL SELECT 'PURE_HOME_LIVING', 'Pure Home + Living', 'pure-home-living', 10, 250, 10000
    UNION ALL SELECT 'PVR', 'PVR', 'pvr', 19, 500, 5000
    UNION ALL SELECT 'RANGRITI', 'Rangriti', 'rangriti', 8, 500, 5000
    UNION ALL SELECT 'RAREISM', 'Rareism', 'rareism', 10, 500, 10000
    UNION ALL SELECT 'RAREZ', 'Rare''z', 'rarez', 10, 500, 10000
    UNION ALL SELECT 'RARE_ONES', 'Rare Ones', 'rare-ones', 10, 500, 10000
    UNION ALL SELECT 'RARE_RABBIT', 'Rare Rabbit', 'rare-rabbit', 10, 500, 10000
    UNION ALL SELECT 'RITU_KUMAR', 'RITU KUMAR Luxe', 'ritu-kumar', 10, 1000, 10000
    UNION ALL SELECT 'SALTY', 'Salty', 'salty', 27, 250, 5000
    UNION ALL SELECT 'SHIVA_ORGANIC', 'Shiva Organic', 'shiva-organic', 16, 500, 500
    UNION ALL SELECT 'SHOPY_VISION', 'Shopy Vision', 'shopy-vision', 10, 500, 5000
    UNION ALL SELECT 'SKECHERS', 'Skechers', 'skechers', 10, 500, 5000
    UNION ALL SELECT 'SKULLCANDY', 'Skullcandy', 'skullcandy', 10, 1000, 5000
    UNION ALL SELECT 'SMILE_FOUNDATION', 'Smile Foundation', 'smile-foundation', 12, 500, 5000
    UNION ALL SELECT 'SNITCH', 'Snitch', 'snitch', 10, 250, 5000
    UNION ALL SELECT 'SOCH_APPARELS', 'Soch', 'soch-apparels', 8, 100, 5000
    UNION ALL SELECT 'SOLARA', 'Solara', 'solara', 9, 1000, 10000
    UNION ALL SELECT 'SOULFLOWER', 'Soulflower', 'soulflower', 17, 500, 10000
    UNION ALL SELECT 'SPEEDO', 'Speedo', 'speedo', 13, 100, 2000
    UNION ALL SELECT 'SSUNSU', 'SSUNSU', 'ssunsu', 12, 500, 5000
    UNION ALL SELECT 'SUBSCRIPTION_BY_ZOMATO', 'Subscription on Zomato', 'subscription-by-zomato', 4, 1000, 10000
    UNION ALL SELECT 'SUNSCOOP', 'Sunscoop', 'sunscoop', 22, 250, 1000
    UNION ALL SELECT 'SUPERBOTTOMS', 'Superbottoms', 'superbottoms', 15, 500, 2000
    UNION ALL SELECT 'SURAT_DIAMONDS', 'Surat Diamonds', 'surat-diamonds', 18, 1000, 2000
    UNION ALL SELECT 'SWEET_TRUTH', 'Sweet Truth', 'sweet-truth', 10, 500, 2000
    UNION ALL SELECT 'SWIGGY', 'Swiggy', 'swiggy-gv', 4, 250, 5000
    UNION ALL SELECT 'SWIGGY_INSTAMART', 'Swiggy Instamart - Money Voucher', 'swiggy-instamart-money-voucher', 4, 250, 5000
    UNION ALL SELECT 'TATA_CLIQ', 'Tata CLiQ', 'tata-cliq', 10, 1000, 10000
    UNION ALL SELECT 'TATA_CLIQ_LUXURY', 'Tata CLiQ Luxury', 'tata-cliq-luxury', 10, 500, 10000
    UNION ALL SELECT 'TATTVA_SPA', 'Tattva Spa', 'tattva-spa', 15, 1500, 5000
    UNION ALL SELECT 'TEGO', 'TEGO', 'tego', 14, 1000, 2000
    UNION ALL SELECT 'TEKNE', 'Tekne', 'tekne', 8, 500, 10000
    UNION ALL SELECT 'THE_BODY_SHOP', 'The Body Shop', 'the-body-shop', 3, 500, 1000
    UNION ALL SELECT 'THE_GOOD_BOWL', 'The Good Bowl', 'the-good-bowl', 10, 500, 2000
    UNION ALL SELECT 'THE_HOUSE_OF_RARE', 'The House of Rare', 'the-house-of-rare', 10, 500, 2000
    UNION ALL SELECT 'THE_MAN_COMPANY', 'The Man Company', 'the-man-company', 16, 250, 2000
    UNION ALL SELECT 'TONI_AND_GUY_LUZO_GIFT_CARD', 'Toni & Guy (Luzo)', 'toni-and-guy-luzo-gift-card', 9, 250, 10000
    UNION ALL SELECT 'TUMI', 'TUMI Luxe', 'tumi', 10, 1000, 10000
    UNION ALL SELECT 'TYPSY_BEAUTY', 'Typsy Beauty', 'typsy-beauty', 18, 250, 2000
    UNION ALL SELECT 'UBER', 'Uber', 'uber', 3, 100, 1000
    UNION ALL SELECT 'URBAN_COMPANY', 'Urban Company', 'urban-company', 3, 250, 10000
    UNION ALL SELECT 'URBAN_SPACE', 'Urban Space', 'urban-space', 8, 500, 5000
    UNION ALL SELECT 'VINZBERRY', 'Vinzberry', 'vinzberry', 22, 250, 2500
    UNION ALL SELECT 'WELLBEING_NUTRITION', 'Wellbeing Nutrition', 'wellbeing-nutrition', 14, 500, 5000
    UNION ALL SELECT 'WENDYS', 'Wendy''s', 'wendy''s', 10, 500, 2000
    UNION ALL SELECT 'WEST_ELM', 'WEST ELM Luxe', 'west-elm', 10, 1000, 10000
    UNION ALL SELECT 'WHAT_S_UP_WELLNESS', 'What''s Up Wellness', 'whats-up-wellness', 15, 250, 2500
    UNION ALL SELECT 'WONDERCHEF', 'Wonderchef', 'wonderchef', 12, 500, 10000
    UNION ALL SELECT 'WOODLAND', 'Woodland', 'woodland', 10, 250, 5000
    UNION ALL SELECT 'YATRA', 'Yatra Voucher', 'yatra-voucher', 45, 500, 500
    UNION ALL SELECT 'YATRA_HOTEL_GIFT_CARD', 'Yatra Hotel', 'yatra-hotel-gift-card', 13, 1000, 5000
    UNION ALL SELECT 'ZOMATO', 'Zomato', 'zomato-gift-card', 4, 1000, 10000
    UNION ALL SELECT 'ZOOM_CAR', 'Zoomcar', 'zoomcar', 10, 500, 5000
    UNION ALL SELECT 'ZOUK', 'Zouk', 'zouk', 13, 500, 2000;

START TRANSACTION;
INSERT INTO merchants (code, name, website_url, is_active, created_at)
SELECT store_code, store_name, CONCAT('https://www.gyftr.com/', page), 1, UTC_TIMESTAMP(6)
FROM gyftr_cards
ON DUPLICATE KEY UPDATE merchants.id = merchants.id;

-- The unconfirmed rates from 23 December end where these begin.
UPDATE voucher_offers SET valid_until = '2026-12-24', updated_at = UTC_TIMESTAMP(6)
WHERE seller = 'GyFTR' AND valid_from < '2026-12-24' AND valid_until > '2026-12-24';

INSERT INTO voucher_offers (merchant_id, code, seller, discount_percent, denomination, maximum_face_value,
    allows_coupons, valid_from, valid_until, source_url, verified_at, created_at)
SELECT m.id, CONCAT('GYFTR_', c.store_code), 'GyFTR', c.percent, c.smallest, c.largest, 0,
    '2026-12-24', '2027-01-24', CONCAT('https://www.gyftr.com/', c.page), '2026-12-24', UTC_TIMESTAMP(6)
FROM gyftr_cards c JOIN merchants m ON m.code = c.store_code
ON DUPLICATE KEY UPDATE voucher_offers.id = voucher_offers.id;
COMMIT;
DROP TEMPORARY TABLE gyftr_cards;
SELECT COUNT(*) AS gyftr_offers FROM voucher_offers WHERE seller = 'GyFTR' AND valid_from = '2026-12-24';
