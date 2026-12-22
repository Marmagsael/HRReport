INSERT IGNORE INTO MainPis.Menu (Id, Type, IdParent, Indent, Icon, DispText, Action, Odr) VALUES
 (2424, 'Dtl-Report', 2401, 1, 'fa-solid fa-truck-field', 'Supplier', '14/2424', 2397),
 (2425, 'Dtl-Report', 2401, 1, 'fa-solid fa-boxes-packing', 'Receiving', '14/2425', 2399),
 (2428, 'Dtl-Report', 2401, 1, 'fa-solid fa-clipboard-list', 'Request', '14/2428', 2400),
 (2426, 'Dtl-Report', 2401, 1, 'fa-solid fa-dolly', 'Issuance', '14/2426', 2401),
 (2427, 'Dtl-Report', 2401, 1, 'fa-solid fa-user-check', 'Approvers', '14/2427', 2403),
 (2429, 'Dtl-Report', 2401, 1, 'fa-solid fa-user-shield', 'Accountability', '14/2429', 2402);
UPDATE MainPis.Menu SET Odr = 2403 WHERE Id = 2427 AND Odr = 2402;
INSERT IGNORE INTO MainPis.Menu (Id, Type, IdParent, Indent, Icon, DispText, Action, Odr) VALUES (2430, 'SHdr-Report', 2000, 1, 'fa-solid fa-right-left', 'Inventory Transaction', NULL, 2430);
UPDATE MainPis.Menu SET IdParent = 2430 WHERE Id IN (2425, 2426, 2428, 2429) AND IdParent = 2401;
INSERT IGNORE INTO MainPis.Menu (Id, Type, IdParent, Indent, Icon, DispText, Action, Odr) VALUES (2431, 'Dtl-Report', 2430, 1, 'fa-solid fa-scale-balanced', 'Adjustment', '14/2431', 2404);
INSERT IGNORE INTO MainPis.Menu (Id, Type, IdParent, Indent, Icon, DispText, Action, Odr) VALUES (2440, 'SHdr-Report', 2000, 1, 'fa-solid fa-chart-column', 'Inventory Report', NULL, 2440);
INSERT IGNORE INTO MainPis.Menu (Id, Type, IdParent, Indent, Icon, DispText, Action, Odr) VALUES (2441, 'Dtl-Report', 2440, 1, 'fa-solid fa-arrow-right-arrow-left', 'Inventory Movement', '14/2441', 2441);
INSERT IGNORE INTO MainPis.Menu (Id, Type, IdParent, Indent, Icon, DispText, Action, Odr) VALUES (2442, 'Dtl-Report', 2440, 1, 'fa-solid fa-address-card', 'Stock Card', '14/2442', 2442);
INSERT IGNORE INTO MainPis.Menu (Id, Type, IdParent, Indent, Icon, DispText, Action, Odr) VALUES (2443, 'Dtl-Report', 2440, 1, 'fa-solid fa-boxes-stacked', 'Stock On Hand', '14/2443', 2443);
INSERT IGNORE INTO MainPis.Menu (Id, Type, IdParent, Indent, Icon, DispText, Action, Odr) VALUES (2444, 'Dtl-Report', 2440, 1, 'fa-solid fa-user-shield', 'Accountability Report', '14/2444', 2444);
UPDATE MainPis.Menu SET Odr = 2398 WHERE Id = 2423 AND IdParent = 2401;
DELETE FROM MainPis.Menu WHERE IdParent = 2401 AND Id IN (2403, 2404, 2405, 2406);
UPDATE MainPis.Menu SET DispText = 'Usage', Icon = 'fa-solid fa-palette' WHERE Id = 2409;
UPDATE MainPis.Menu SET DispText = 'Tags', Icon = 'fa-solid fa-hashtag' WHERE Id = 2421;
UPDATE MainPis.Menu SET DispText = 'Unit of Measurement', Icon = 'fa-solid fa-ruler' WHERE Id = 2422;
UPDATE MainPis.Menu SET IdParent = 2401, Indent = 1, DispText = 'Items', Icon = 'fa-solid fa-boxes-stacked', Odr = 2389 WHERE Id = 2402 AND IdParent <> 2401;
UPDATE MainPis.Menu SET DispText = CASE Id WHEN 2407 THEN 'Category' WHEN 2408 THEN 'Type' WHEN 2410 THEN 'Make' WHEN 2420 THEN 'Model' END WHERE Id IN (2407, 2408, 2410, 2420) AND DispText LIKE 'Equipment %';
UPDATE MainPis.Menu SET CoTypeCode = 'SEC' WHERE Id IN (2201, 2203, 2213) AND CoTypeCode = 'ALL';
