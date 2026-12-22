CREATE TABLE IF NOT EXISTS `invaccountabilitydtl` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `InvAccountabilityHdrId` int(10) unsigned DEFAULT '0',
  `ReceivingDtlId` int(10) unsigned DEFAULT '0',
  `InvItemId` int(10) unsigned DEFAULT '0',
  `TagNo` varchar(30) DEFAULT NULL,
  `SerialNo` varchar(30) DEFAULT NULL,
  `Qty` decimal(18,2) DEFAULT '0.00',
  `up` decimal(18,2) DEFAULT '0.00',
  `ItemCondition` char(15) DEFAULT NULL,
  `PrevAccountabilityDtlId` int(10) unsigned DEFAULT NULL,
  `IsCurrentHolder` tinyint(1) DEFAULT '1',
  `Remarks` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_hdr` (`InvAccountabilityHdrId`),
  KEY `idx_rcvdtl` (`ReceivingDtlId`),
  KEY `idx_tag_current` (`TagNo`,`IsCurrentHolder`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invaccountabilityhdr` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `DocNo` varchar(20) DEFAULT NULL,
  `DocDate` date DEFAULT NULL,
  `TransType` char(10) DEFAULT NULL,
  `DivId` int(11) DEFAULT NULL,
  `DeptId` int(11) DEFAULT NULL,
  `SecId` int(11) DEFAULT NULL,
  `ClNumber` varchar(5) DEFAULT NULL,
  `EmpNumber` varchar(10) DEFAULT NULL,
  `LocationId` int(10) unsigned DEFAULT '0',
  `FromEmpNumber` varchar(10) DEFAULT NULL,
  `FromClNumber` varchar(5) DEFAULT NULL,
  `IssuedBy` varchar(10) DEFAULT NULL,
  `ApprovedBy` varchar(10) DEFAULT NULL,
  `Remarks` varchar(255) DEFAULT NULL,
  `status` char(10) DEFAULT NULL,
  `CreatedBy` varchar(10) DEFAULT NULL,
  `CreatedAt` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `uq_docno` (`DocNo`),
  KEY `idx_emp` (`EmpNumber`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invcategory` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `Code` varchar(10) DEFAULT '',
  `Name` varchar(75) DEFAULT '',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Code` (`Code`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invitems` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `itemcode` char(25) NOT NULL,
  `itemname` char(80) NOT NULL DEFAULT '',
  `barcode` char(15) NOT NULL DEFAULT '',
  `sku` char(30) NOT NULL DEFAULT '',
  `InvCategoryId` int(11) DEFAULT NULL,
  `InvTypeId` int(11) DEFAULT NULL,
  `InvUsageId` int(11) DEFAULT NULL,
  `InvMakeId` int(11) DEFAULT NULL,
  `InvModelId` int(11) DEFAULT NULL,
  `uom` char(10) NOT NULL DEFAULT '',
  `ReorderLvl` decimal(18,4) NOT NULL DEFAULT '0.0000',
  `lifespan` int(10) unsigned NOT NULL DEFAULT '0',
  `stock` decimal(18,4) DEFAULT '0.0000',
  `minStock` decimal(18,4) DEFAULT '0.0000',
  `MonitorInv` int(11) DEFAULT '1',
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invitemstags` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `InvItemId` int(11) DEFAULT NULL,
  `InvTagsId` int(11) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `InvItemId` (`InvItemId`,`InvTagsId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invmake` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `Code` varchar(10) DEFAULT '',
  `Name` varchar(75) DEFAULT '',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Code` (`Code`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invmodel` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `Code` varchar(10) DEFAULT '',
  `Name` varchar(75) DEFAULT '',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `uq_trn_grp` (`Code`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invreceivingdtl` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `ReceivingHdrId` int(10) unsigned DEFAULT '0',
  `InvItemId` int(10) unsigned DEFAULT '0',
  `qtyRcvd` decimal(18,2) DEFAULT '0.00',
  `QtyReserved` decimal(18,2) DEFAULT '0.00',
  `QtyIssued` decimal(18,2) DEFAULT '0.00',
  `Expiration` date DEFAULT NULL,
  `LocationId` int(10) unsigned DEFAULT '0',
  `up` decimal(18,2) DEFAULT '0.00',
  `status` char(10) DEFAULT NULL,
  `SerialNo` varchar(30) DEFAULT NULL,
  `LicNo` varchar(30) DEFAULT NULL,
  `TagNo` varchar(30) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invreceivinghdr` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `TransNo` int(10) unsigned DEFAULT '0',
  `PoNo` char(15) DEFAULT '',
  `InvSupplierId` int(10) unsigned DEFAULT '0',
  `DocDate` date DEFAULT NULL,
  `Status` char(15) DEFAULT 'New',
  `DelvryType` char(10) DEFAULT 'Partial',
  `PayTerms` char(25) DEFAULT '',
  `DrNo` char(30) DEFAULT '',
  `InvDateRcvd` date DEFAULT NULL,
  `RefNo` char(25) DEFAULT '',
  `UserId` int(10) unsigned DEFAULT '0',
  `LogDate` datetime DEFAULT NULL,
  `PostedDate` datetime DEFAULT NULL,
  `PostedBy` int(10) unsigned DEFAULT '0',
  `VoidDate` datetime DEFAULT NULL,
  `VoidBy` int(10) unsigned DEFAULT '0',
  PRIMARY KEY (`Id`),
  KEY `idx_supplier` (`InvSupplierId`),
  KEY `idx_transno` (`TransNo`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invsupplier` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `Code` varchar(10) DEFAULT '',
  `Name` varchar(80) DEFAULT '',
  `Tin` varchar(25) DEFAULT '',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Code` (`Code`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invtags` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `Code` varchar(10) DEFAULT '',
  `Name` varchar(75) DEFAULT '',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Code` (`Code`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invtype` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `Code` varchar(10) DEFAULT '',
  `Name` varchar(75) DEFAULT '',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Code` (`Code`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invuom` (
  `CodeS` varchar(10) NOT NULL,
  `CodeM` varchar(10) NOT NULL DEFAULT '',
  PRIMARY KEY (`CodeS`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
INSERT  IGNORE INTO `invtype` VALUES (1,'EXPND','Expendable'),(2,'NEXPD','Non-Expendable'),(3,'SEXPD','Semi-Expendable'),(4,'FRSLE','For Sale');
INSERT  IGNORE INTO `invusage` VALUES (1,'FIU','For Internal Use'),(2,'FS','For Sale'),(3,'FDIST','For Distribution');
INSERT IGNORE INTO `invuom` VALUES ('pc','pcs'),('box','boxes'),('pack','packs'),('set','sets'),('pair','pairs'),('roll','rolls'),('ream','reams'),('lot','lots');

INSERT IGNORE INTO `invtags` (`Code`, `Name`) VALUES ('SOLD','Can be sold'),('ACCT','For accountability'),('ADMIN','For admin use'),('OFFICE','For office use');
CREATE TABLE IF NOT EXISTS `invapprover` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `EmpNumber` varchar(5) DEFAULT NULL,
  `Active` tinyint(1) DEFAULT '1',
  `UserId` int(10) unsigned DEFAULT '0',
  `LogDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_emp` (`EmpNumber`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invrequesthdr` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `TransNo` int(10) unsigned DEFAULT '0',
  `DocDate` date DEFAULT NULL,
  `ClNumber` varchar(5) DEFAULT NULL,
  `DeptId` int(10) unsigned DEFAULT '0',
  `SecId` int(10) unsigned DEFAULT '0',
  `EmpNumber` varchar(5) DEFAULT NULL,
  `Remarks` varchar(255) DEFAULT '',
  `Status` char(15) DEFAULT 'New',
  `RequestedBy` int(10) unsigned DEFAULT '0',
  `LogDate` datetime DEFAULT NULL,
  `SubmittedDate` datetime DEFAULT NULL,
  `ApprovedBy` int(10) unsigned DEFAULT '0',
  `ApprovedDate` datetime DEFAULT NULL,
  `RejectReason` varchar(255) DEFAULT '',
  `ApproverId` int(10) unsigned DEFAULT '0',
  `RequestedEmpNumber` varchar(5) DEFAULT NULL,
  `DivId` int(10) unsigned DEFAULT '0',
  PRIMARY KEY (`Id`),
  KEY `idx_transno` (`TransNo`),
  KEY `idx_status` (`Status`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invrequestdtl` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `RequestHdrId` int(10) unsigned DEFAULT '0',
  `InvItemId` int(10) unsigned DEFAULT '0',
  `Qty` decimal(18,2) DEFAULT '0.00',
  `QtyIssued` decimal(18,2) DEFAULT '0.00',
  PRIMARY KEY (`Id`),
  KEY `idx_hdr` (`RequestHdrId`),
  KEY `idx_item` (`InvItemId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invissuancehdr` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `TransNo` int(10) unsigned DEFAULT '0',
  `RequestHdrId` int(10) unsigned DEFAULT '0',
  `DocDate` date DEFAULT NULL,
  `ClNumber` varchar(5) DEFAULT NULL,
  `DeptId` int(10) unsigned DEFAULT '0',
  `SecId` int(10) unsigned DEFAULT '0',
  `EmpNumber` varchar(5) DEFAULT NULL,
  `Remarks` varchar(255) DEFAULT '',
  `Status` char(15) DEFAULT 'New',
  `UserId` int(10) unsigned DEFAULT '0',
  `LogDate` datetime DEFAULT NULL,
  `PostedDate` datetime DEFAULT NULL,
  `PostedBy` int(10) unsigned DEFAULT '0',
  `VoidDate` datetime DEFAULT NULL,
  `VoidBy` int(10) unsigned DEFAULT '0',
  `DocType` char(1) DEFAULT 'I',
  `DivId` int(10) unsigned DEFAULT '0',
  PRIMARY KEY (`Id`),
  KEY `idx_transno` (`TransNo`),
  KEY `idx_cl` (`ClNumber`),
  KEY `idx_emp` (`EmpNumber`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invissuancedtl` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `IssuanceHdrId` int(10) unsigned DEFAULT '0',
  `InvItemId` int(10) unsigned DEFAULT '0',
  `ReceivingDtlId` int(10) unsigned DEFAULT '0',
  `RequestDtlId` int(10) unsigned DEFAULT '0',
  `Qty` decimal(18,2) DEFAULT '0.00',
  `up` decimal(18,2) DEFAULT '0.00',
  `SerialNo` varchar(30) DEFAULT '',
  `TagNo` varchar(30) DEFAULT '',
  `QtyReturned` decimal(18,2) DEFAULT '0.00',
  PRIMARY KEY (`Id`),
  KEY `idx_hdr` (`IssuanceHdrId`),
  KEY `idx_rcvdtl` (`ReceivingDtlId`),
  KEY `idx_reqdtl` (`RequestDtlId`),
  KEY `idx_item` (`InvItemId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invreturn` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `IssuanceDtlId` int(10) unsigned DEFAULT '0',
  `DocDate` date DEFAULT NULL,
  `Qty` decimal(18,2) DEFAULT '0.00',
  `ItemCondition` varchar(20) DEFAULT 'Good',
  `Remarks` varchar(255) DEFAULT '',
  `Status` char(10) DEFAULT 'Active',
  `UserId` int(10) unsigned DEFAULT '0',
  `LogDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_dtl` (`IssuanceDtlId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invadjustmenthdr` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `TransNo` int(10) unsigned DEFAULT '0',
  `DocDate` date DEFAULT NULL,
  `Reason` varchar(20) DEFAULT 'Physical Count',
  `CountType` varchar(10) DEFAULT 'Non-blind',
  `Remarks` varchar(255) DEFAULT '',
  `Status` char(15) DEFAULT 'New',
  `ApproverId` int(10) unsigned DEFAULT '0',
  `CreatedBy` int(10) unsigned DEFAULT '0',
  `LogDate` datetime DEFAULT NULL,
  `SubmittedDate` datetime DEFAULT NULL,
  `ApprovedBy` int(10) unsigned DEFAULT '0',
  `ApprovedDate` datetime DEFAULT NULL,
  `RejectReason` varchar(255) DEFAULT '',
  `PostedDate` datetime DEFAULT NULL,
  `PostedBy` int(10) unsigned DEFAULT '0',
  `VoidDate` datetime DEFAULT NULL,
  `VoidBy` int(10) unsigned DEFAULT '0',
  PRIMARY KEY (`Id`),
  KEY `idx_transno` (`TransNo`),
  KEY `idx_status` (`Status`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
CREATE TABLE IF NOT EXISTS `invadjustmentdtl` (
  `Id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `AdjustmentHdrId` int(10) unsigned DEFAULT '0',
  `InvItemId` int(10) unsigned DEFAULT '0',
  `Qty` decimal(18,2) DEFAULT '0.00',
  `QtyBefore` decimal(18,2) DEFAULT '0.00',
  `ReceivingDtlId` int(10) unsigned DEFAULT '0',
  `up` decimal(18,2) DEFAULT '0.00',
  `SerialNo` varchar(30) DEFAULT '',
  `TagNo` varchar(30) DEFAULT '',
  PRIMARY KEY (`Id`),
  KEY `idx_hdr` (`AdjustmentHdrId`),
  KEY `idx_item` (`InvItemId`),
  KEY `idx_rcvdtl` (`ReceivingDtlId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
