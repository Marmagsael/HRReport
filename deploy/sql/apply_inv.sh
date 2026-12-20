#!/bin/bash
# usage: MYSQL_PWD=... ./apply_inv.sh <host> <port> <user>
H=${1:-127.0.0.1}; P=${2:-3306}; U=${3:-systemuser}
M=${MYSQL_CMD:-"mysql -h $H -P $P -u $U"}
$M -N -e "select distinct trim(OldPis) from main.userscompany where OldPis is not null and trim(OldPis) <> ''" | while read s; do
  if [ "$($M -N -e "select count(*) from information_schema.schemata where schema_name='$s'")" = "1" ]; then
    [ "$($M -N -e "select count(*) from information_schema.columns where table_schema='$s' and lower(table_name)='invuom' and lower(column_name)='quantify'")" != "0" ] && $M -e "DROP TABLE $s.InvUom"
    $M -D "$s" < "$(dirname "$0")/inv_tables.sql" && echo "ok $s" || echo "FAILED $s"
    for c in "PostedDate datetime DEFAULT NULL" "PostedBy int unsigned DEFAULT '0'" "VoidDate datetime DEFAULT NULL" "VoidBy int unsigned DEFAULT '0'"; do
      n=${c%% *}
      [ "$($M -N -e "select count(*) from information_schema.columns where table_schema='$s' and lower(table_name)='invreceivinghdr' and lower(column_name)=lower('$n')")" = "0" ] && $M -e "ALTER TABLE $s.InvReceivingHdr ADD COLUMN $c"
    done
    for t in "invissuancehdr DocType char(1) DEFAULT 'I'" "invissuancedtl QtyReturned decimal(18,2) DEFAULT '0.00'" "invrequesthdr ApproverId int unsigned DEFAULT '0'" "invrequesthdr DivId int unsigned DEFAULT '0'" "invissuancehdr DivId int unsigned DEFAULT '0'" "invrequesthdr RequestedEmpNumber varchar(5) DEFAULT NULL"; do
      tb=${t%% *}; r=${t#* }; n=${r%% *}
      [ "$($M -N -e "select count(*) from information_schema.columns where table_schema='$s' and lower(table_name)='$tb' and lower(column_name)=lower('$n')")" = "0" ] && $M -e "ALTER TABLE $s.$tb ADD COLUMN $r"
    done
  else echo "skip $s (no schema)"; fi
done
[ -z "$SKIP_MENU" ] && { $M < "$(dirname "$0")/inv_menu.sql" && echo "ok menu"; }
