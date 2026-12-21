# Certificate Mappings

This document describes how SOAP types from the TracesNT service are mapped to the Defra contract types. Shared type mappings are reused across all certificate types.

---

## Certificates

### Intra — `EuIntraCertificateType` → `DefraUNVTDINTRAProfile`

| Target field | Source path | Notes |
|---|---|---|
| `$model` | `"defra/certificate-internal/1"` | const default |
| `$type` | `"intra"` | const default |
| `exchangedDocument.documentTypeCode` | `SPSCertificate.SPSExchangedDocument.TypeCode.Value` | profile-specific type `DefraUNVTDINTRAProfileExchangedDocument`; only `documentTypeCode` is mapped |
| `specifiedConsignment[0]` | `SPSCertificate.SPSConsignment` | single-item list; see [Consignment](#consignment--spsconsignmenttype) |
| `laboratoryObservationResult` | `null` | `SPSConsignmentItemLaboratoryTest` not mapped in v1 |

---

### CHED — `ChedCertificateType` → `DefraUNVTDCHEDProfile`

| Target field | Source path | Notes |
|---|---|---|
| `$model` | `"defra/certificate-internal/1"` | const default |
| `$type` | `"ched"` | const default |
| `exchangedDocument.documentTypeCode` | `SPSCertificate.SPSExchangedDocument.TypeCode.Value` | profile-specific const `636` applied via profile (shared ExchangedDocument type) |
| `specifiedConsignment` | `SPSCertificate.SPSConsignment` | maps to a see [Consignment](#consignment--spsconsignmenttype) object |
| `laboratoryObservationResult` | `null` | `SPSConsignmentItemLaboratoryTest` not mapped in v1 |

---

---

## Shared Types

### `ExchangedDocument` ← `SPSExchangedDocumentType`

| Target field | Source path | Notes |
|---|---|---|
| `name` | `Name[].Value` | [language-preferred](#language-selection) |
| `identifier` | `ID.Value` | required |
| `documentTypeCode` | `TypeCode.Value` | e.g. `"856"` |
| `documentStatusCode` | `StatusCode.Value` | e.g. `"1"` |
| `issueDateTime` | `IssueDateTime.Item` | ISO 8601; see [Date/Time Handling](#datetime-handling) |
| `revisionDateTime` | `IncludedSPSNote` where `SubjectCode = LAST_UPDATE_DATETIME` | latest note content parsed as ISO 8601; omitted if no such note. The note itself stays in `includedNote` |
| `issuer` | `IssuerSPSParty` | see [TradeParty](#tradeparty--spspartytype); the party responsible for issuing the document |
| `includedNote` | `IncludedSPSNote[]` | see [IncludedNote](#includednote--spsnotetype); omitted if empty |
| `referenceDocument` | `ReferenceSPSReferencedDocument[]` | see [ReferencedDocument](#referenceddocument--spsreferenceddocumenttype); omitted if empty |
| `firstSignatoryAuthentication` | `SignatorySPSAuthentication` where `TypeCode = 4` (Inspection) | see [Authentication](#authentication--spsauthenticationtype); matched by type code, not position |
| `secondSignatoryAuthentication` | `SignatorySPSAuthentication` where `TypeCode = 1` (Clearance) | |
| `thirdSignatoryAuthentication` | `SignatorySPSAuthentication` where `TypeCode = 8` (Container inspection) | |

---

### `Consignment` ← `SPSConsignmentType`

| Target field | Source path | Notes |
|---|---|---|
| `availabilityDueDateTime` | `AvailabilityDueDateTime.Item` | ISO 8601 |
| `exportExitDateTime` | `ExportExitDateTime.Item` | ISO 8601 |
| `consignorParty` | `ConsignorSPSParty` | see [TradeParty](#tradeparty--spspartytype) |
| `consigneeParty` | `ConsigneeSPSParty` | see [TradeParty](#tradeparty--spspartytype) |
| `despatchParty` | `DespatchSPSParty` | see [TradeParty](#tradeparty--spspartytype) |
| `deliveryParty` | `DeliverySPSParty` | see [TradeParty](#tradeparty--spspartytype) |
| `carrier` | `CarrierSPSParty` | see [TradeParty](#tradeparty--spspartytype) |
| `customsTransitAgentParty` | `CustomsTransitAgentSPSParty` | see [TradeParty](#tradeparty--spspartytype) |
| `exportCountry` | `ExportSPSCountry` | see [TradeCountry](#tradecountry--spscountrytype) |
| `originCountry` | `OriginSPSCountry` | see [TradeCountry](#tradecountry--spscountrytype) |
| `importCountry` | `ImportSPSCountry` | see [TradeCountry](#tradecountry--spscountrytype) |
| `reExportCountry` | `ReExportSPSCountry[]` | list; omitted if empty, see [TradeCountry](#tradecountry--spscountrytype) |
| `transitCountry` | `TransitSPSCountry[]` | list; omitted if empty, see [TradeCountry](#tradecountry--spscountrytype) |
| `transitTradeCountry` | `TransitSPSCountry[]` | see [TradeCountry](#tradecountry--spscountrytype) |
| `unloadingBaseportLocation` | `UnloadingBaseportSPSLocation` | see [LogisticsLocation](#logisticslocation--spslocationtype) |
| `loadingBaseportLocation` | `LoadingBaseportSPSLocation` | see [LogisticsLocation](#logisticslocation--spslocationtype) |
| `examinationEvent` | `ExaminationSPSEvent` | see [ExaminationEvent](#examinationevent--spseventtype); omitted when the source element carries no location data |
| `utilizedLogisticsTransportEquipment` | `UtilizedSPSTransportEquipment[]` | see [LogisticsTransportEquipment](#logisticstransportequipment--spstransportequipmenttype); omitted if empty |
| `mainCarriageLogisticsTransportMovement` | `MainCarriageSPSTransportMovement[]` | list, one entry per carriage leg; see [LogisticsTransportMovement](#logisticstransportmovement--spstransportmovementtype); omitted if empty |
| `includedConsignmentItem` | `IncludedSPSConsignmentItem[]` | see [ConsignmentItem](#consignmentitem--spsconsignmentitemtype); omitted if empty |

---

### `TradeParty` ← `SPSPartyType`

| Target field | Source path | Notes |
|---|---|---|
| `identifier` | `ID.Value` | |
| `name` | `Name.Value` | |
| `partyRoleCode` | `RoleCode` | [coded value](#coded-values): `value` ← `RoleCode.Value`, `name` ← `RoleCode.name`, `urlId` from `RoleCode.listID`; omitted if absent |
| `partyTypeCode` | `TypeCode[]` | list of [coded values](#coded-values); a party can carry codes from more than one TRACES list, all are mapped (entries with no value are skipped); omitted if empty |
| `postalAddress` | `SpecifiedSPSAddress` | see [TradeAddress](#tradeaddress--spsaddresstype) |
| `definedContact[0].personName` | `SpecifiedSPSPerson.Name.Value` | single person; omitted if no person |

---

### `TradeAddress` ← `SPSAddressType`

| Target field | Source path | Notes |
|---|---|---|
| `postcodeCode` | `PostcodeCode.Value` | |
| `lineOne` | `LineOne.Value` | |
| `lineTwo` | `LineTwo.Value` | |
| `cityName` | `CityName.Value` | |
| `countryId` | `CountryID.Value` | |
| `countryName` | `CountryName.Value` | |
| `countrySubDivisionName` | `CountrySubDivisionName.Value` | |

---

### `TradeCountry` ← `SPSCountryType`

| Target field | Source path | Notes |
|---|---|---|
| `code` | `ID` / `Name` | [coded value](#coded-values): `value` ← `ID.Value` (ISO 3166-1 alpha-2 e.g. `"GB"`), `name` ← `Name[].Value` [language-preferred](#language-selection) |
| `subordinateTradeCountrySubDivision` | `SubordinateSPSCountrySubDivision[]` | one per entry, in source order; see [TradeCountrySubDivision](#tradecountrysubdivision--spscountrysubdivisiontype); omitted if absent |

---

### `TradeCountrySubDivision` ← `SPSCountrySubDivisionType`

| Target field | Source path | Notes |
|---|---|---|
| `identifier` | `ID.Value` | codelist identifier where the sub-division carries one (e.g. a codelist-named region); absent on a positional authority wrapper (`44`/`42`/`41`) |
| `urlId` | `ID.schemeID` | codelist URI via [codelist rule](#coded-values) |
| `name` | `Name[].Value` | [language-preferred](#language-selection); the region name, e.g. `"Greater London"` |
| `hierarchicalLevelCode` | `HierarchicalLevelCode` | [coded value](#coded-values): `value` ← `HierarchicalLevelCode.Value`, `name` ← `HierarchicalLevelCode.name`; omitted if absent |
| `functionTypeCode.content` | `FunctionTypeCode.Value` | UNCL3227 code as a string (`XmlEnumCode`) |
| `functionTypeCode.name` | `FunctionTypeCode.name` | human-readable label as sent, e.g. `"Region of Origin"` |
| `activityAuthorizedParty` | `ActivityAuthorizedSPSParty[]` | [party](#tradeparty--spspartytype) per authority; `partyRoleCode` distinguishes `RA` central, `VG` local, `CM` customs / border control post; omitted if empty |

---

### `LogisticsLocation` ← `SPSLocationType`

| Target field | Source path | Notes |
|---|---|---|
| `identifier` | `ID.Value` | bare location identifier e.g. `"GBDVR1"` |
| `urlId` | `ID.schemeID` | codelist/register the identifier is drawn from (e.g. `un_locode`), expressed as a `https://traces-codelists.ec.europa.eu/{schemeID}` URI; omitted if no scheme |
| `name` | `Name[].Value` | [language-preferred](#language-selection) |
| `typeCode` | `null` | no SOAP source on `SPSLocationType` |
| `postalAddress` | `null` | no SOAP source on `SPSLocationType` |

`SPSLocationType` carries only `ID` and `Name`, so `typeCode` and `postalAddress` are unmapped.

---

### `Authentication` ← `SPSAuthenticationType`

| Target field | Source path | Notes |
|---|---|---|
| `typeCode` | `TypeCode.Value` | raw code e.g. `"4"` |
| `governmentActionTypeCode` | `TypeCode.name` | human-readable label e.g. `"Inspection"` |
| `actualDateTime` | `ActualDateTime.Item` | ISO 8601 |
| `provider` | `ProviderSPSParty` | see [TradeParty](#tradeparty--spspartytype) |
| `includedClause` | `IncludedSPSClause[]` | see [Clause](#clause--spsclausetype); omitted if empty |

---

### `Clause` ← `SPSClauseType`

| Target field | Source path | Notes |
|---|---|---|
| `identifier` | `ID.Value` | |
| `content` | `Content[].Value` | [neutral-preferred](#language-selection): `null` languageID → context language → first entry |

---

### `IncludedNote` ← `SPSNoteType`

| Target field | Source path | Notes |
|---|---|---|
| `type` | `"Note"` | const default |
| `subject` | `SubjectCode.Value` | raw subject code e.g. `"REFUSAL_REASON"` |
| `content` | `Content[].Value` | every content element, in source order; omitted if no content elements |
| `contentCode` | `ContentCode[]` | list of [coded values](#coded-values): `value` ← code value, `urlId` ← `listID` attribute; one entry per `ContentCode` element; omitted if empty |

**Behaviours to be aware of:**

- **Repeated notes with the same `SubjectCode`** — multiple `IncludedSPSNote` elements can share the same `SubjectCode` (e.g. `REFUSAL_REASON`). Each maps to a separate `IncludedNote` object in the JSON array; they are not merged.
- **Multiple `ContentCode` values per note** — a single `IncludedSPSNote` can carry more than one `ContentCode`, each with a distinct `listID` that carries different semantic meaning (e.g. `refusal_reason` vs `refusal_reason_extent`). All are preserved as a list.
- **`Content` alongside or instead of `ContentCode`** — `Content` may appear with no `ContentCode` (e.g. a datetime value) or alongside `ContentCode` (e.g. a free-text establishment name). Both fields are always mapped independently and neither is treated as optional.

---

### `ReferencedDocument` ← `SPSReferencedDocumentType`

| Target field | Source path | Notes |
|---|---|---|
| `typeCode` | `TypeCode.Value` | e.g. `"856"` |
| `relationshipTypeCode` | `RelationshipTypeCode.Value` | e.g. `"CAW"` |
| `identifier` | `ID.Value` | |
| `attachmentBinaryObject` | `AttachmentBinaryObject[]` | one entry per attachment, in source order; see [AttachmentBinaryObject](#attachmentbinaryobject--binaryobjecttype); omitted if empty |
| `information` | `[Information.Value]` | single value wrapped in list; omitted if absent |

---

### `AttachmentBinaryObject` ← `BinaryObjectType`

Attachments are carried by reference; the file content is never embedded.

| Target field | Source path | Notes |
|---|---|---|
| `format` | `@format` | e.g. `"url"` |
| `mimeCode` | `@mimeCode` | e.g. `"text/url"`; TRACES does not send it for stored files |
| `uri` | `@uri` | see below |
| `documentId` | `@uri` | the `{documentId}` of a `uri:documentid:{documentId}` uri; omitted for plain links |
| `filename` | `@filename` | |

**`uri`:**

- **A stored TRACES file** (`uri:documentid:817708`) is never exposed by its TRACES reference. On a CHED it becomes this gateway's attachment endpoint, `/certificates/cheds/{chedId}/attachments/{documentId}`. INTRA and DOCOM have no attachment endpoint, so their stored files carry `documentId` and `filename` but no `uri`.
- **A plain link**, such as the TRACES certificate page (`format="url"`), is passed through as it is.

---

### `ConsignmentItem` ← `SPSConsignmentItemType`

| Target field | Source path | Notes |
|---|---|---|
| `natureIdCargo` | `NatureIdentificationSPSCargo[]` | see [CargoNature](#cargonature--spsscargotype); omitted if empty |
| `includedTradeLineItem` | `IncludedSPSTradeLineItem[]` | see [TradeLineItem](#tradelineitem--spstradelineitemtype); omitted if empty |

---

### `TradeLineItem` ← `SPSTradeLineItemType`

| Target field | Source path | Notes |
|---|---|---|
| `sequenceNumeric` | `SequenceNumeric.Value` | |
| `description` | `Description[].Value` | [language-preferred list](#language-selection); omitted if none match |
| `scientificName` | `ScientificName.Value` | [language-preferred](#language-selection) with fixed Latin (`la`); omitted if none present |
| `netWeight` | `NetWeightMeasure` | see [UneceWeightMeasure](#uneceweightmeasure--measuretype) |
| `grossWeight` | `GrossWeightMeasure` | |
| `netVolume` | `NetVolumeMeasure` | see [UneceMeasure](#unecemeasure--measuretype) |
| `originCountry` | `OriginSPSCountry[]` | first entry; line-level origin, see [TradeCountry](#tradecountry--spscountrytype) |
| `appliedProcess` | `AppliedSPSProcess[]` | see [AppliedProcess](#appliedprocess--spsprocesstype); omitted if empty |
| `applicableClassification` | `ApplicableSPSClassification[]` | see [ApplicableClassification](#applicableclassification--spsclassificationtype); omitted if empty |
| `physicalReferencedLogisticsPackage` | `PhysicalSPSPackage[]` | see [LogisticsPackage](#logisticspackage--spspackagetype); omitted if empty |
| `referenceDocument` | `ReferenceSPSReferencedDocument[]` | line-level documents and their attachments (e.g. laboratory reports); see [ReferencedDocument](#referenceddocument--spsreferenceddocumenttype); omitted if empty |

---

### `LogisticsTransportMovement` ← `SPSTransportMovementType`

| Target field | Source path | Notes |
|---|---|---|
| `identifier` | `ID.Value` | transport identifier (vessel name, flight number, vehicle registration); the register is named by `urlId` |
| `urlId` | `ID.schemeID` | codelist URI via [coded value rule](#coded-values) (e.g. `road_vehicle_registration`) |
| `modeCode` | `ModeCode.Value` | UN/EDIFACT Rec 19 code as an integer, e.g. `3` (Road); parsed from the `[XmlEnum]` value |
| `transportContractRelatedReferencedDocument` | `null` | no SOAP source |
| `arrivalEvent` | `null` | no SOAP source |
| `departureEvent` | `null` | no SOAP source |

BSP's separate conveyance-name slot was removed upstream, where `identifier` became the single home for the means-of-transport identification; TRACES carries that identification on the movement `ID` (with its register on `schemeID`), so the old `UsedSPSTransportMeans.Name` fallback is not used.

`SPSConsignment.MainCarriageSPSTransportMovement` is a SOAP array and the contract slot is now a
list (the SPS profile collapses BSP's pre/main/on-carriage split into this single slot, with one
entry per carriage leg). Every element is mapped; an empty or absent array maps to `null`.

---

### `CargoNature` ← `SPSCargoType`

| Target field | Source path | Notes |
|---|---|---|
| `typeCode` | `TypeCode.Value` | UN/CEFACT cargo type e.g. `"1"` |

---

### `ApplicableClassification` ← `SPSClassificationType`

| Target field | Source path | Notes |
|---|---|---|
| `systemId` | `SystemID.Value` | classification system identifier e.g. `"CN"` |
| `systemName` | `SystemName[].Value` | [language-preferred](#language-selection) |
| `classCode` | `ClassCode.Value` | [coded value](#coded-values): `value` ← code e.g. `"0201"`, `urlId` built from the `class_code_system` codelist keyed by `SystemID.Value`; omitted if no code |
| `className` | `ClassName[].Value` | [language-preferred list](#language-selection); omitted if empty |

---

### `LogisticsPackage` ← `SPSPackageType`

| Target field | Source path | Notes |
|---|---|---|
| `levelCode` | `LevelCode.Value` | numeric; omitted if non-numeric |
| `typeCode` | `TypeCode.Value` | UN/CEFACT package type e.g. `"43"` |
| `itemQuantity` | `ItemQuantity.Value` | |

---

### `UneceWeightMeasure` ← `MeasureType`

| Target field | Source path | Notes |
|---|---|---|
| `content` | `Value` | decimal value expressed as string |
| `unitCode` | `unitCode` | UN/CEFACT Rec 20 unit e.g. `"KGM"` |
| `unitCodeListVersionId` | `unitCodeListVersionID` | e.g. `"rec20"` |

### `UneceMeasure` ← `MeasureType`

| Target field | Source path | Notes |
|---|---|---|
| `content` | `Value` | decimal value expressed as string |
| `unitCode` | `unitCode` | open UN/CEFACT Rec 20 unit e.g. `"LTR"` |
| `unitCodeListVersionId` | `unitCodeListVersionID` | e.g. `"rec20"` |

---

### `AppliedProcess` ← `SPSProcessType`

| Target field | Source path | Notes |
|---|---|---|
| `typeCode` | `TypeCode.Value` | UN/CEFACT 7187 process type as a string |
| `urlId` | `TypeCode.listID` | codelist URI via [coded value rule](#coded-values) |
| `operatorParty` | `OperatorSPSParty` | see [TradeParty](#tradeparty--spspartytype); omitted if absent |

`CompletionSPSPeriod`, `ApplicableSPSProcessCharacteristic` and `OperationSPSCountry` have no target slot on the contract and are not mapped.

---

### `ExaminationEvent` ← `SPSEventType`

| Target field | Source path | Notes |
|---|---|---|
| `occurrenceLogisticsLocation` | `OccurrenceSPSLocation` | see [LogisticsLocation](#logisticslocation--spslocationtype) |

The SOAP event carries only the occurrence location, so `scheduledOccurrenceDateTime` and `actualOccurrenceDateTime` have no source and are left null. The event is emitted only when the location has at least one of identifier, scheme URI or name; an empty element is dropped rather than emitted as an empty object.

---

### `LogisticsTransportEquipment` ← `SPSTransportEquipmentType`

| Target field | Source path | Notes |
|---|---|---|
| `identifier` | `ID.Value` | e.g. a container number |
| `urlId` | `ID.schemeID` | codelist URI via [coded value rule](#coded-values) |
| `affixedLogisticsSeal` | `AffixedSPSSeal[]` | see [LogisticsSeal](#logisticsseal--spssealtype); omitted if empty |

### `LogisticsSeal` ← `SPSSealType`

| Target field | Source path | Notes |
|---|---|---|
| `identifier` | `ID.Value` | |
| `urlId` | `ID.schemeID` | codelist URI via [coded value rule](#coded-values) |

`SettingSPSTemperature` and the seal's `MaximumID` / `IssuingSPSParty` have no target slot and are not mapped.

---

## Language Selection

The language used for text fields is driven by the `Accept-Language` request header. The primary language tag is extracted (e.g. `en` from `en-GB,en;q=0.9`) and passed as a `MappingContext` through the mapper chain. It also controls the `ISO2AlphaLanguageCode` sent to the TracesNT SOAP service, so the service itself returns text in the requested language where possible.

Most `TextType[]` fields use one of two strategies:

| Strategy | Behaviour | Used by |
|---|---|---|
| **language-preferred** | Context language first; falls back to entries with no `languageID` (`null`); returns `null` if neither found | `name`, `systemName`, `description` list, `className` list |
| **neutral-preferred** | Entries with no `languageID` first (canonical codes); then context language; then first available | `content` on `Clause` |

Some fields use a fixed language regardless of context:

| Field | Fixed language | Reason |
|---|---|---|
| `scientificName` | `la` (Latin) | Scientific names are always Latin |

Fields not backed by `TextType[]` (e.g. addresses, codes, identifiers) are unaffected by language selection.

---

## Date/Time Handling

All date/time fields are output in ISO 8601 format. The source may supply either a structured date-time value or a pre-formatted string; both are handled transparently. A missing date/time maps to `null`.

## Type Code Representation

Type codes are always expressed as their numeric wire values (e.g. `"856"`) rather than descriptive names. Where a human-readable label is also available alongside the code, both are mapped to separate target fields.

## Coded Values

Several fields are mapped to a shared `CodedValue` shape rather than a bare string:

| Field | Source | Notes |
|---|---|---|
| `value` | the code itself | required |
| `name` | the SOAP `name` attribute / language-selected label | human-readable label; omitted if absent |
| `urlId` | the codelist the value is drawn from | a `https://traces-codelists.ec.europa.eu/{listId}` URI; `listId` comes from the source `listID` attribute (e.g. `"3035"` for party role codes) or a fixed codelist name (e.g. `class_code_system`); omitted when no codelist is known |

Fields using this shape: `TradeCountry.code`, `TradeParty.partyRoleCode`, `TradeParty.partyTypeCode[]`, `ApplicableClassification.classCode`, and `IncludedNote.contentCode[]`.
