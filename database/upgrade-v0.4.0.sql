-- ============================================================================
--  ClinicSystem v0.4.0 upgrade for an existing `clinic` database.
--  Run once:  mysql -u root -p < database/upgrade-v0.4.0.sql
--
--  - Adds tblactivitylog: every save, edit and delete now leaves a line,
--    readable from Activity log on the patient screen.
--  - Nothing else changes and no existing data is touched. The app creates
--    this table itself on first use, so running this is optional; it is here
--    so an administrator can create it ahead of time.
-- ============================================================================

USE `clinic`;

CREATE TABLE IF NOT EXISTS `tblactivitylog` (
  `id` int(10) unsigned NOT NULL AUTO_INCREMENT,
  `actorrole` varchar(20) NOT NULL DEFAULT 'System',
  `actorid` int(11) DEFAULT NULL,
  `module` varchar(100) NOT NULL,
  `action` varchar(100) NOT NULL,
  `recordid` int(11) DEFAULT NULL,
  `loggedat` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `idx_activitylog_loggedat` (`loggedat`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
