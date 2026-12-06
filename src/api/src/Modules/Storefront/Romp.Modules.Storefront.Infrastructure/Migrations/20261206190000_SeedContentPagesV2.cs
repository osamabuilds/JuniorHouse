using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Romp.Modules.Storefront.Infrastructure.Persistence;

#nullable disable

namespace Romp.Modules.Storefront.Infrastructure.Migrations
{
    /// <summary>
    /// The approved storefront content (docs/content/pages.json, spec content-pages-v2): the ten content pages in the ContentPage block format, equal to
    /// the storefront's built-in launch set (<c>launch-pages.ts</c>; the contract spec compares the two), and the two new Help links. Safe on a database the
    /// owner has already edited, like SeedSeasonNavigation: a page is replaced only while it is still the original launch page (inserted by a migration,
    /// never updated, and every block the same), the new pages (faq, care-guide) are added only when the address is free, the footer links are added only
    /// while the footer is still the original one, and anything the owner changed is left exactly as it is. The settings version is bumped so the draft
    /// shows as changed; nothing is published, and every page stays a draft until the owner publishes it (publishing is still blocked by ST-17 while a
    /// quoted fact is empty). Privacy and terms stay drafts and need a legal review before publishing.
    /// </summary>
    [DbContext(typeof(StfrDbContext))]
    [Migration("20261206190000_SeedContentPagesV2")]
    public partial class SeedContentPagesV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
DO $$
DECLARE pid bigint; bid bigint; col bigint; pos smallint; changed boolean := false;
BEGIN
    -- delivery: replaced only while it is still the original launch page (inserted by a migration, never updated, every block too).
    SELECT "ID" INTO pid FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'delivery' AND "TTL" = 'Delivery' AND "INSR_BY" = 'migration' AND "UPDT_BY" IS NULL;
    IF pid IS NOT NULL
       AND (SELECT count(*) FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid) = 5
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK" b WHERE b."PAGE_MAIN_ID" = pid AND (b."INSR_BY" <> 'migration' OR b."UPDT_BY" IS NOT NULL))
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK_ITM" i JOIN "STFR"."PAGE_BLCK" b ON b."ID" = i."PAGE_BLCK_ID" WHERE b."PAGE_MAIN_ID" = pid AND (i."INSR_BY" <> 'migration' OR i."UPDT_BY" IS NOT NULL)) THEN
        DELETE FROM "STFR"."PAGE_BLCK_ITM" WHERE "PAGE_BLCK_ID" IN (SELECT "ID" FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid);
        DELETE FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid;
        UPDATE "STFR"."PAGE_MAIN" SET "TTL" = 'Delivery across Pakistan', "META_DSCR" = 'Where we deliver in Pakistan, how long it takes and what it costs. Cash on delivery on every order, with tracking from the day it ships.' WHERE "ID" = pid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,1,2,'We deliver children''s clothes across Pakistan. Every order is checked, folded and packed by hand before it leaves us, and you can pay in cash when it arrives.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,2,1,'Where we deliver, how long it takes and what it costs',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,3,6,'',0,6,'Delivery by city',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,4,2,'Times are counted in working days from the day your order is confirmed. Big cities are usually quickest; smaller towns can take a day or two longer, especially around Eid and public holidays.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,5,1,'Cash on delivery',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,6,2,'You can pay in cash on every order. After you order, we ask you to confirm it, so the parcel only travels when you really want it:',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,7,3,'',0,NULL,NULL,true,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,0,'Tap Confirm my order on the order page or in your confirmation email, or reply on WhatsApp if you chose WhatsApp updates.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,0,'If we have not heard from you, our team calls you to confirm.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,0,'Once confirmed, your order is packed and handed to the courier.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,8,5,'Please keep the exact amount ready for the rider, and keep your phone on so they can reach you on the day.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,9,1,'Paying online',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,10,2,'Where they are shown at checkout, you can also pay online with JazzCash, Easypaisa or a debit or credit card. You complete the payment on the provider''s secure page; we never see or store your card details.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,11,1,'Tracking your parcel',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,12,2,'When the courier collects your parcel, we send you its tracking number. You can follow it any time on Track your order, using your order number and the mobile number you ordered with, without signing in.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,13,1,'If a delivery is missed',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,14,2,'If the rider cannot reach you, the courier tries again, usually on the next working day. If a parcel cannot be delivered after a few tries, it comes back to us and the order is cancelled. Nothing is charged for a cash on delivery order that was not delivered.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,15,1,'Questions about a delivery',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,16,2,'Message us with your order number and we will find out for you.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,17,6,'',0,1,'WhatsApp',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,18,6,'',0,3,'When we reply',false,now(),'migration') RETURNING "ID" INTO bid;
        changed := true;
    END IF;
    pid := NULL;
    -- exchanges: replaced only while it is still the original launch page (inserted by a migration, never updated, every block too).
    SELECT "ID" INTO pid FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'exchanges' AND "TTL" = 'Exchanges' AND "INSR_BY" = 'migration' AND "UPDT_BY" IS NULL;
    IF pid IS NOT NULL
       AND (SELECT count(*) FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid) = 6
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK" b WHERE b."PAGE_MAIN_ID" = pid AND (b."INSR_BY" <> 'migration' OR b."UPDT_BY" IS NOT NULL))
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK_ITM" i JOIN "STFR"."PAGE_BLCK" b ON b."ID" = i."PAGE_BLCK_ID" WHERE b."PAGE_MAIN_ID" = pid AND (i."INSR_BY" <> 'migration' OR i."UPDT_BY" IS NOT NULL)) THEN
        DELETE FROM "STFR"."PAGE_BLCK_ITM" WHERE "PAGE_BLCK_ID" IN (SELECT "ID" FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid);
        DELETE FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid;
        UPDATE "STFR"."PAGE_MAIN" SET "TTL" = 'Exchanges and returns', "META_DSCR" = 'Wrong size? Exchange it easily. How Romp Kids exchanges work, how long you have, what we accept and how to start, step by step.' WHERE "ID" = pid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,1,2,'Children grow quickly, and a size that looked right online does not always fit on the day. If something is not right, we will help you put it right.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,2,1,'How long you have',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,3,6,'',0,4,'Exchange window',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,4,1,'What we can accept',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,5,6,'',0,5,'Conditions',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,6,2,'Please keep the tags on and the item unworn and unwashed while you try it, so it can be exchanged without question.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,7,1,'How to exchange, step by step',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,8,3,'',0,NULL,NULL,true,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,0,'Message us on WhatsApp with your order number, the item and the size you would like instead.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,0,'We check the new size is in stock and tell you how to send the item back.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,0,'When we receive it, we check it and send out the new size.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,9,1,'If the size you want is sold out',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,10,2,'If the size you need is not in stock, we will tell you straight away and agree with you what to do next. You can also tap Notify me on the product page and we will email you once when that size is back.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,11,1,'Faulty or wrong item',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,12,2,'If something arrives damaged, faulty or not what you ordered, message us within the exchange window with a photo and your order number, and we will put it right first.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,13,5,'Not sure which size to choose next time? Our size guide explains how to measure in two minutes.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,14,6,'',0,1,'Start an exchange on WhatsApp',false,now(),'migration') RETURNING "ID" INTO bid;
        changed := true;
    END IF;
    pid := NULL;
    -- size-guide: replaced only while it is still the original launch page (inserted by a migration, never updated, every block too).
    SELECT "ID" INTO pid FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'size-guide' AND "TTL" = 'Size guide' AND "INSR_BY" = 'migration' AND "UPDT_BY" IS NULL;
    IF pid IS NOT NULL
       AND (SELECT count(*) FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid) = 6
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK" b WHERE b."PAGE_MAIN_ID" = pid AND (b."INSR_BY" <> 'migration' OR b."UPDT_BY" IS NOT NULL))
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK_ITM" i JOIN "STFR"."PAGE_BLCK" b ON b."ID" = i."PAGE_BLCK_ID" WHERE b."PAGE_MAIN_ID" = pid AND (i."INSR_BY" <> 'migration' OR i."UPDT_BY" IS NOT NULL)) THEN
        DELETE FROM "STFR"."PAGE_BLCK_ITM" WHERE "PAGE_BLCK_ID" IN (SELECT "ID" FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid);
        DELETE FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid;
        UPDATE "STFR"."PAGE_MAIN" SET "TTL" = 'Kids size guide, 1Y to 8Y', "META_DSCR" = 'Kids size guide from 1Y to 8Y: how to measure, typical height, chest and waist for each size, and how to choose between two sizes.' WHERE "ID" = pid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,1,2,'Our sizes run from 1Y to 8Y, named by age. Age is only a starting point: children of the same age can be very different sizes, so measuring takes the guesswork out.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,2,1,'How to measure',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,3,3,'',0,NULL,NULL,true,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,0,'Ask your child to stand straight and relaxed, in light clothing and without shoes.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,0,'Height: stand them against a wall and measure from the floor to the top of the head.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,0,'Chest: measure around the fullest part of the chest, just under the arms, keeping the tape level and snug but not tight.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,0,'Waist: measure around the natural waist, just above the tummy button.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,4,1,'Body measurements for each size',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,5,2,'These are typical body measurements of a child who wears each size, so you can compare them with your own child. They are a guide made from Pakistani and international size charts; children vary, so measure first.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,6,4,'',0,NULL,'Typical body measurements for each size, in centimetres',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,0,'Size',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,1,'Height',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,2,'Chest',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,3,'Waist',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,0,'1Y',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,1,'74 to 80 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,2,'48 to 50 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,3,'46 to 48 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,0,'2Y',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,1,'86 to 92 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,2,'51 to 53 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,3,'49 to 51 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,0,'3Y',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,1,'92 to 98 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,2,'53 to 55 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,3,'50 to 52 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,5,0,'4Y',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,5,1,'98 to 104 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,5,2,'55 to 57 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,5,3,'52 to 53 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,6,0,'5Y',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,6,1,'104 to 110 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,6,2,'57 to 59 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,6,3,'53 to 55 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,7,0,'6Y',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,7,1,'110 to 116 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,7,2,'59 to 61 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,7,3,'54 to 56 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,8,0,'7Y',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,8,1,'116 to 122 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,8,2,'61 to 64 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,8,3,'55 to 57 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,9,0,'8Y',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,9,1,'122 to 128 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,9,2,'64 to 67 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,9,3,'56 to 58 cm',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,7,1,'Body size and garment size are different',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,8,2,'The table above is your child''s body. The size chart on each product page shows the garment itself, laid flat, which is always a little bigger so there is room to move. A relaxed T-shirt or a puffer jacket measures more than a fitted top in the same size. To choose, compare your child''s measurements with the table above, then check the product''s own chart for the fit of that piece.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,9,1,'Between two sizes',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,10,2,'Choose the larger size. There is room to grow, and sleeves and hems are easy to turn up for a season.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,11,1,'Tips for each kind of piece',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,12,3,'',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,0,'T-shirts and polos: choose their usual size for a neat fit, one up for a relaxed, oversized look.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,0,'Sweaters and hoodies: one size up leaves room for a T-shirt underneath in winter.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,0,'Jackets and puffers: go one size up if they will wear a sweater underneath on cold days.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,0,'Jeans, joggers and trousers: check the waist first, then length; legs can be rolled up.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,5,0,'Shorts: check the waist; most of ours have an elasticated or adjustable waist.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,6,0,'Dresses and frocks: check the chest; length changes little between sizes.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,13,5,'Still unsure? Send us your child''s height and chest measurement on WhatsApp and we will suggest a size.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,14,6,'',0,1,'Ask us about sizes',false,now(),'migration') RETURNING "ID" INTO bid;
        changed := true;
    END IF;
    pid := NULL;
    -- our-story: replaced only while it is still the original launch page (inserted by a migration, never updated, every block too).
    SELECT "ID" INTO pid FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'our-story' AND "TTL" = 'Our story' AND "INSR_BY" = 'migration' AND "UPDT_BY" IS NULL;
    IF pid IS NOT NULL
       AND (SELECT count(*) FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid) = 5
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK" b WHERE b."PAGE_MAIN_ID" = pid AND (b."INSR_BY" <> 'migration' OR b."UPDT_BY" IS NOT NULL))
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK_ITM" i JOIN "STFR"."PAGE_BLCK" b ON b."ID" = i."PAGE_BLCK_ID" WHERE b."PAGE_MAIN_ID" = pid AND (i."INSR_BY" <> 'migration' OR i."UPDT_BY" IS NOT NULL)) THEN
        DELETE FROM "STFR"."PAGE_BLCK_ITM" WHERE "PAGE_BLCK_ID" IN (SELECT "ID" FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid);
        DELETE FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid;
        UPDATE "STFR"."PAGE_MAIN" SET "TTL" = 'Our story', "META_DSCR" = 'Romp Kids makes western clothes for children aged 1 to 8 in Pakistan: comfortable, honest pieces built for play and made to be handed down.' WHERE "ID" = pid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,1,2,'Romp makes western clothes for children aged 1 to 8: T-shirts, sweaters, jackets, jeans, shorts and dresses for the way children really live. They run, climb, spin and sit on the floor, so their clothes should let them.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,2,1,'Comfortable first',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,3,2,'We start with soft cotton, fleece and denim, cut with room to move. Seams are finished so they do not rub, and waistbands are kind to growing tummies. If a piece is not comfortable, it does not make the collection.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,4,1,'Made to last, and to be handed down',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,5,2,'We keep our collections small and our colours calm, so pieces mix with each other and last beyond one season. Good clothes for children should be passed on to a younger brother, sister or cousin.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,6,1,'Honest and easy to shop',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,7,2,'Clear sizes by age, real measurements on every product, prices that include any discount, cash on delivery on every order and a real person to talk to on WhatsApp. That is how we would want to shop for our own children.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,8,1,'Made in Pakistan',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,9,2,'Our clothes are made in Pakistan and checked by our own team before they reach you. Read how on our Made in Pakistan page.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        changed := true;
    END IF;
    pid := NULL;
    -- made-in-pakistan: replaced only while it is still the original launch page (inserted by a migration, never updated, every block too).
    SELECT "ID" INTO pid FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'made-in-pakistan' AND "TTL" = 'Made in Pakistan' AND "INSR_BY" = 'migration' AND "UPDT_BY" IS NULL;
    IF pid IS NOT NULL
       AND (SELECT count(*) FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid) = 5
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK" b WHERE b."PAGE_MAIN_ID" = pid AND (b."INSR_BY" <> 'migration' OR b."UPDT_BY" IS NOT NULL))
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK_ITM" i JOIN "STFR"."PAGE_BLCK" b ON b."ID" = i."PAGE_BLCK_ID" WHERE b."PAGE_MAIN_ID" = pid AND (i."INSR_BY" <> 'migration' OR i."UPDT_BY" IS NOT NULL)) THEN
        DELETE FROM "STFR"."PAGE_BLCK_ITM" WHERE "PAGE_BLCK_ID" IN (SELECT "ID" FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid);
        DELETE FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid;
        UPDATE "STFR"."PAGE_MAIN" SET "TTL" = 'Made in Pakistan', "META_DSCR" = 'How Romp Kids clothes are made in Pakistan and checked before they reach you: from the factory floor to quality checks, labels and your door.' WHERE "ID" = pid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,1,2,'Every Romp piece is made in Pakistan, by makers who know cloth, and checked by our own team before it is offered to you.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,2,1,'From the factory to your door',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,3,3,'',0,NULL,NULL,true,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,0,'We design each piece and agree its fabric, sizes and colours with a maker we know.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,0,'When the clothes arrive, our quality team inspects them against the design, including checks made for children''s safety.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,0,'Only pieces that pass are labelled with their size and barcode and put on our shelves.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,0,'When you order, your pieces are picked, checked again and packed by hand.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,4,1,'Fabric and care you can see',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,5,2,'Every product page shows what the piece is made of and how to wash it, so you know exactly what your child will be wearing.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,6,1,'Small batches',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,7,2,'We make in small batches and add new pieces through the season. It means less waste, and that a favourite size may sell out; tap Notify me and we will tell you when it is back.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        changed := true;
    END IF;
    pid := NULL;
    -- contact: replaced only while it is still the original launch page (inserted by a migration, never updated, every block too).
    SELECT "ID" INTO pid FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'contact' AND "TTL" = 'Contact' AND "INSR_BY" = 'migration' AND "UPDT_BY" IS NULL;
    IF pid IS NOT NULL
       AND (SELECT count(*) FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid) = 4
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK" b WHERE b."PAGE_MAIN_ID" = pid AND (b."INSR_BY" <> 'migration' OR b."UPDT_BY" IS NOT NULL))
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK_ITM" i JOIN "STFR"."PAGE_BLCK" b ON b."ID" = i."PAGE_BLCK_ID" WHERE b."PAGE_MAIN_ID" = pid AND (i."INSR_BY" <> 'migration' OR i."UPDT_BY" IS NOT NULL)) THEN
        DELETE FROM "STFR"."PAGE_BLCK_ITM" WHERE "PAGE_BLCK_ID" IN (SELECT "ID" FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid);
        DELETE FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid;
        UPDATE "STFR"."PAGE_MAIN" SET "TTL" = 'Contact us', "META_DSCR" = 'Talk to Romp Kids about an order, a size or an exchange. WhatsApp is quickest; email works too. Our hours and how to reach us.' WHERE "ID" = pid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,1,2,'We are glad to help with an order, a size, an exchange or anything else. The quickest way to reach us is WhatsApp.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,2,6,'',0,1,'WhatsApp',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,3,6,'',0,2,'Email',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,4,6,'',0,3,'When we reply',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,5,1,'To help us answer quickly',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,6,3,'',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,0,'Your order number, if it is about an order (it starts with RM).',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,0,'The mobile number you ordered with.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,0,'For sizes: your child''s age, height and chest measurement.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,0,'For a faulty item: a photo.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,7,5,'You can check where your order is at any time on Track your order, without signing in.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        changed := true;
    END IF;
    pid := NULL;
    -- faq: a new page, added only when the address is free.
    IF NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'faq') THEN
        INSERT INTO "STFR"."PAGE_MAIN" ("SLUG","TTL","META_DSCR","PAGE_STS_ID","INSR_DTE","INSR_BY") VALUES ('faq','Questions and answers','Answers about ordering kids clothes from Romp: cash on delivery, confirming your order, delivery times, tracking, sizes, exchanges and payments.',1,now(),'migration') RETURNING "ID" INTO pid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,1,2,'The questions parents ask us most. If yours is not here, message us and we will answer.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,2,1,'Ordering',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,3,1,'Do I need an account to order?',3,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,4,2,'No. You can check out as a guest with your name, mobile number and address. An account lets you see your orders and save addresses.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,5,1,'Why do I need to confirm a cash on delivery order?',3,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,6,2,'So the parcel only travels when you really want it. Tap Confirm my order on the order page or in your email, or reply on WhatsApp. If we have not heard from you, we call you. If we cannot reach you after two calls, the order is cancelled a day later and nothing is charged.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,7,1,'Can I change my order after placing it?',3,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,8,2,'Message us as soon as possible with your order number. Before your order is packed we will tell you what we can change; if a change is not possible, we can cancel it so you can order again.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,9,1,'Payment',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,10,1,'How can I pay?',3,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,11,2,'Cash on delivery is available on every order. Where shown at checkout, you can also pay online with JazzCash, Easypaisa or a debit or credit card, on the provider''s secure page.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,12,1,'Do prices include discounts?',3,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,13,2,'Yes. Sale prices already include the discount, and the amount you save is shown next to the price.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,14,1,'Delivery',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,15,1,'How long does delivery take, and what does it cost?',3,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,16,2,'It depends on your city; our Delivery page shows the times and charges for each one.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,17,1,'How do I track my parcel?',3,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,18,2,'Use Track your order with your order number and mobile number, or Track your parcel with the tracking number we send you.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,19,1,'What if I miss the rider?',3,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,20,2,'The courier tries again, usually the next working day. Keep your phone on so they can reach you.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,21,1,'Sizes and exchanges',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,22,1,'Which size should I choose?',3,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,23,2,'Our sizes go from 1Y to 8Y. Measure your child''s height and chest and compare with the size chart on the product page. Between two sizes, choose the larger one.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,24,1,'Can I exchange a size?',3,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,25,2,'Yes. Our Exchanges page explains how long you have and how to start; it takes one WhatsApp message.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,26,1,'A size I want is sold out. Will it come back?',3,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,27,2,'Often, yes. Tap Notify me under the sizes and we will email you once when it is back.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        changed := true;
    END IF;
    pid := NULL;
    -- care-guide: a new page, added only when the address is free.
    IF NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'care-guide') THEN
        INSERT INTO "STFR"."PAGE_MAIN" ("SLUG","TTL","META_DSCR","PAGE_STS_ID","INSR_DTE","INSR_BY") VALUES ('care-guide','Caring for kids clothes','How to wash and look after children''s cotton T-shirts, sweaters, jeans and puffer jackets so they stay soft, keep their colour and last longer.',1,now(),'migration') RETURNING "ID" INTO pid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,1,2,'A little care keeps children''s clothes soft, bright and ready to hand down. Always follow the care label first; these tips help in between.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,2,1,'Everyday washing',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,3,3,'',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,0,'Turn clothes inside out, especially prints and denim, to protect colours and graphics.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,0,'Wash in cool or lukewarm water with similar colours.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,0,'Close zips and fasten buttons so they do not catch other pieces.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,0,'Dry in the shade: strong sun fades colours quickly.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,4,1,'Piece by piece',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,5,3,'',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,0,'Cotton T-shirts and dresses: gentle wash, reshape while damp, iron on the reverse.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,0,'Sweaters and knits: wash cool on a gentle cycle and dry flat so they keep their shape.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,0,'Fleece and hoodies: avoid fabric softener, which flattens the fluff.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,0,'Jeans and denim: wash less often and inside out; the colour lasts longer.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,5,0,'Puffer jackets: spot clean small marks; when you wash, use a gentle cycle and dry fully before storing.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,6,1,'Stains',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,7,2,'Treat stains as soon as you can with cold water: hot water can set food and grass stains. Dab, do not rub, then wash as usual.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,8,5,'Every product page lists the fabric and how to wash that piece.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        changed := true;
    END IF;
    pid := NULL;
    -- privacy: replaced only while it is still the original launch page (inserted by a migration, never updated, every block too).
    SELECT "ID" INTO pid FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'privacy' AND "TTL" = 'Privacy' AND "INSR_BY" = 'migration' AND "UPDT_BY" IS NULL;
    IF pid IS NOT NULL
       AND (SELECT count(*) FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid) = 0
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK" b WHERE b."PAGE_MAIN_ID" = pid AND (b."INSR_BY" <> 'migration' OR b."UPDT_BY" IS NOT NULL))
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK_ITM" i JOIN "STFR"."PAGE_BLCK" b ON b."ID" = i."PAGE_BLCK_ID" WHERE b."PAGE_MAIN_ID" = pid AND (i."INSR_BY" <> 'migration' OR i."UPDT_BY" IS NOT NULL)) THEN
        DELETE FROM "STFR"."PAGE_BLCK_ITM" WHERE "PAGE_BLCK_ID" IN (SELECT "ID" FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid);
        DELETE FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid;
        UPDATE "STFR"."PAGE_MAIN" SET "TTL" = 'Privacy', "META_DSCR" = 'How Romp Kids collects, uses and protects your personal information when you shop with us, and how to see or delete it.' WHERE "ID" = pid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,1,5,'Draft for legal review. Do not publish until a lawyer has checked it against current Pakistani law (including PECA 2016) and the bracketed details are filled in.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,2,2,'This page explains what personal information [Business legal name] ("Romp", "we") collects when you use romp.pk, why, and how you can see, change or delete it.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,3,1,'What we collect',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,4,3,'',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,0,'Order details: your name, mobile number, delivery address and email if you give it, and what you ordered.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,0,'Account details, if you create an account: your email and a password, which we store only in scrambled (hashed) form.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,0,'Messages: what you send us on WhatsApp or by email, and order updates we send you.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,0,'Payments: if you pay online, the payment provider handles your card or wallet details; we never see or store them.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,5,0,'How the site is used: basic technical information such as pages visited, kept to make the site work and improve it.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,5,1,'Why we use it',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,6,3,'',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,1,0,'To deliver your order, confirm cash on delivery orders and keep you updated.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,2,0,'To handle exchanges, questions and complaints.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,3,0,'To send our newsletter, only if you ask for it; every newsletter has an unsubscribe link.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK_ITM" ("PAGE_BLCK_ID","ROW_NO","COLM_NO","TEXT","INSR_DTE","INSR_BY") VALUES (bid,4,0,'To keep the shop safe, for example to stop fraud and misuse.',now(),'migration');
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,7,1,'Who we share it with',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,8,2,'Only with the people who help us run the shop: couriers (to deliver), payment providers (to take online payments) and messaging and email services (to send updates). We do not sell your information.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,9,1,'Children''s information',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,10,2,'Our clothes are for children, but our customers are parents and adults. We do not knowingly collect information from children.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,11,1,'Your choices',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,12,2,'You can ask us to see, correct or delete your information at any time. Message us or email us, and we will reply within [number] working days.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,13,6,'',0,2,'Email',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,14,6,'',0,1,'WhatsApp',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,15,1,'Changes',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,16,2,'If we change this page, we will update the date below. Last updated: [date].',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        changed := true;
    END IF;
    pid := NULL;
    -- terms: replaced only while it is still the original launch page (inserted by a migration, never updated, every block too).
    SELECT "ID" INTO pid FROM "STFR"."PAGE_MAIN" WHERE "SLUG" = 'terms' AND "TTL" = 'Terms' AND "INSR_BY" = 'migration' AND "UPDT_BY" IS NULL;
    IF pid IS NOT NULL
       AND (SELECT count(*) FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid) = 0
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK" b WHERE b."PAGE_MAIN_ID" = pid AND (b."INSR_BY" <> 'migration' OR b."UPDT_BY" IS NOT NULL))
       AND NOT EXISTS (SELECT 1 FROM "STFR"."PAGE_BLCK_ITM" i JOIN "STFR"."PAGE_BLCK" b ON b."ID" = i."PAGE_BLCK_ID" WHERE b."PAGE_MAIN_ID" = pid AND (i."INSR_BY" <> 'migration' OR i."UPDT_BY" IS NOT NULL)) THEN
        DELETE FROM "STFR"."PAGE_BLCK_ITM" WHERE "PAGE_BLCK_ID" IN (SELECT "ID" FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid);
        DELETE FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" = pid;
        UPDATE "STFR"."PAGE_MAIN" SET "TTL" = 'Terms of sale', "META_DSCR" = 'The terms that apply when you buy from Romp Kids: orders, prices, payment, cash on delivery confirmation, delivery, exchanges and contact.' WHERE "ID" = pid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,1,5,'Draft for legal review. Do not publish until a lawyer has checked it and the bracketed details are filled in.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,2,1,'Who we are',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,3,2,'romp.pk is run by [Business legal name], [registered address], [registration or NTN number].',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,4,6,'',0,2,'Email',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,5,6,'',0,1,'WhatsApp',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,6,1,'Your order',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,7,2,'When you place an order you make an offer to buy. A cash on delivery order is accepted when it is confirmed (by you, or by us on a call); an online order is accepted when your payment is confirmed. We may cancel an order we cannot confirm, and tell you if we do.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,8,1,'Prices',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,9,2,'Prices are in Pakistani rupees (Rs.) and include any discount shown. Delivery charges are shown at checkout before you pay. The price you pay is the price shown when you place the order.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,10,1,'Payment',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,11,2,'You can pay in cash on delivery, or online where shown at checkout. Online payments are processed by our payment provider.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,12,1,'Delivery',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,13,2,'Delivery areas, times and charges are shown on our Delivery page. Times are estimates; we will tell you if there is a delay.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,14,1,'Exchanges and returns',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,15,2,'Our exchange policy, including how long you have and the conditions, is on our Exchanges page and applies to every order.',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,16,6,'',0,4,'Exchange window',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,17,6,'',0,5,'Conditions',false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,18,1,'Contact and complaints',2,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        INSERT INTO "STFR"."PAGE_BLCK" ("PAGE_MAIN_ID","SORT_SEQ","BLCK_TYP_ID","TEXT","LVL","FACT_ID","LBL","ORDR_IND","INSR_DTE","INSR_BY") VALUES (pid,19,2,'If something goes wrong, message us first and we will do our best to put it right. These terms are governed by the laws of Pakistan. Last updated: [date].',0,NULL,NULL,false,now(),'migration') RETURNING "ID" INTO bid;
        changed := true;
    END IF;
    pid := NULL;
    -- Footer: "Questions and answers" and "Caring for kids clothes" join the Help column, only while the footer is still the original one
    -- (three columns, fifteen links, all inserted by a migration and never updated). They go in just before Contact.
    SELECT "ID" INTO col FROM "STFR"."FOOT_COLM" WHERE "TTL" = 'Help' ORDER BY "SORT_SEQ" LIMIT 1;
    IF col IS NOT NULL
       AND (SELECT count(*) FROM "STFR"."FOOT_COLM") = 3
       AND (SELECT count(*) FROM "STFR"."FOOT_LINK") = 15
       AND NOT EXISTS (SELECT 1 FROM "STFR"."FOOT_COLM" WHERE "INSR_BY" <> 'migration' OR "UPDT_BY" IS NOT NULL)
       AND NOT EXISTS (SELECT 1 FROM "STFR"."FOOT_LINK" WHERE "INSR_BY" <> 'migration' OR "UPDT_BY" IS NOT NULL)
       AND NOT EXISTS (SELECT 1 FROM "STFR"."FOOT_LINK" WHERE "TGT_REF" IN ('faq', 'care-guide')) THEN
        SELECT "SORT_SEQ" INTO pos FROM "STFR"."FOOT_LINK" WHERE "FOOT_COLM_ID" = col AND "TGT_REF" = 'contact';
        IF pos IS NOT NULL THEN
            UPDATE "STFR"."FOOT_LINK" SET "SORT_SEQ" = "SORT_SEQ" + 2 WHERE "FOOT_COLM_ID" = col AND "SORT_SEQ" >= pos;
            INSERT INTO "STFR"."FOOT_LINK" ("ID","FOOT_COLM_ID","LBL","LINK_TGT_ID","TGT_REF","SORT_SEQ","ACT_IND","INSR_DTE","INSR_BY")
            SELECT COALESCE(MAX("ID"), 0) + 1, col, 'Questions and answers', 2, 'faq', pos, true, now(), 'migration' FROM "STFR"."FOOT_LINK";
            INSERT INTO "STFR"."FOOT_LINK" ("ID","FOOT_COLM_ID","LBL","LINK_TGT_ID","TGT_REF","SORT_SEQ","ACT_IND","INSR_DTE","INSR_BY")
            SELECT COALESCE(MAX("ID"), 0) + 1, col, 'Caring for kids clothes', 2, 'care-guide', pos + 1, true, now(), 'migration' FROM "STFR"."FOOT_LINK";
            changed := true;
        END IF;
    END IF;

    -- The settings version moves on, so the admin shows a change to publish. Nothing is published by this migration.
    IF changed THEN
        UPDATE "STFR"."DRFT_MAIN" SET "VER_NO" = "VER_NO" + 1, "UPDT_DTE" = now(), "UPDT_BY" = 'migration';
    END IF;
END $$;
""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The new pages and links go; replaced wording cannot be restored (the original text lives in the earlier seed).
            migrationBuilder.Sql("""
DELETE FROM "STFR"."FOOT_LINK" WHERE "TGT_REF" IN ('faq', 'care-guide') AND "INSR_BY" = 'migration';
DELETE FROM "STFR"."PAGE_BLCK_ITM" WHERE "PAGE_BLCK_ID" IN (SELECT b."ID" FROM "STFR"."PAGE_BLCK" b JOIN "STFR"."PAGE_MAIN" p ON p."ID" = b."PAGE_MAIN_ID" WHERE p."SLUG" IN ('faq', 'care-guide') AND p."INSR_BY" = 'migration' AND p."UPDT_BY" IS NULL);
DELETE FROM "STFR"."PAGE_BLCK" WHERE "PAGE_MAIN_ID" IN (SELECT "ID" FROM "STFR"."PAGE_MAIN" WHERE "SLUG" IN ('faq', 'care-guide') AND "INSR_BY" = 'migration' AND "UPDT_BY" IS NULL);
DELETE FROM "STFR"."PAGE_MAIN" WHERE "SLUG" IN ('faq', 'care-guide') AND "INSR_BY" = 'migration' AND "UPDT_BY" IS NULL;
""");
        }
    }
}
