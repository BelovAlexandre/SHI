/**
* policy2.0.js
* @fileoverview External Links and Non-HTML Documents
* @version 2.0.0.0
* @copyright 2016 Centers for Disease Control
*/

/** Does global CDC namespace exists? */
CDC = CDC || {};

/**
* @module Policy
* @memberof CDC
*/
CDC.Policy = {};

CDC.Policy.Links = CDC.Policy.Links || (function ($, w, _, g, c) {

	var start,
		debug = false,
		objConfig = {
			// WHITE LISTED HOST SEARCH PATTERNS OR SEARCH STRINGS
			whiteListPatterns : [
				/\.?cdc\.gov$/gi,
				/[a-zA-Z0-9_\-]*\.cdc\.gov$/gi,
				/[a-zA-Z0-9_\-]*\.[a-zA-Z0-9_\-]*\.cdc\.gov$/gi,
				/localhost$/gi,
			],
			// FILE TYPE CONFIGURATIONS
			fileTypeConfig : {
				// PATTERN:
				// "type" : {
				// 	altText : {
				// 		"en_us" : null,
				// 		"es_us" : null
				// 	},
				// 	extensions : [],
				// 	imageClass : null,
				// 	legendClass : null
				// },
				// PDF
				"pdf" : {
					altText : {
						"en_us" : "Adobe PDF file",
						"es_us" : "Archivo PDF"
					},
					extensions : ["pdf"],
					imageClass : "pdf",
					legendClass : "plugin-pdf"
				},
				// WORD
				"word" : {
					altText : {
						"en_us" : "Microsoft Word file",
						"es_us" : "Archivo de Microsoft Word"
					},
					extensions : ["doc","docx","rtf"],
					imageClass : "word",
					legendClass : "plugin-word"
				},
				// TEXT
				"txt" : {
					altText : {
						"en_us" : "Text file",
						"es_us" : "Archivo de Text"
					},
					extensions : ["txt","rtf"],
					imageClass : "txt",
					legendClass : "plugin-text"
				},
				// EXCEL
				"excel" : {
					altText : {
						"en_us" : "Microsoft Excel file",
						"es_us" : "Archivo de Microsoft Excel"
					},
					extensions : ["xls", "xlsx"],
					imageClass : "excel",
					legendClass : "plugin-excel"
				},
				// POWER POINT
				"ppt" : {
					altText : {
						"en_us" : "Microsoft PowerPoint file",
						"es_us" : "Archivo de Microsoft PowerPoint"
					},
					extensions : ["ppt", "pptx"],
					imageClass : "ppt",
					legendClass : "plugin-ppt"
				},
				// AUDIO/VIDEO FILE (GENERIC)
				"wmv" : {
					altText : {
						"en_us" : "Audio/Video file",
						"es_us" : "Archivo de audio o video"
					},
					extensions : ["avi","mp3","mp4","mpg","mpeg","wmv","wav","wma","aiff","aaf"],
					imageClass : "wmv",
					legendClass : "plugin-wmv"
				},
				// ZIP FILE
				"zip" : {
					altText : {
						"en_us" : "Zip Archive file",
						"es_us" : "Archivo en formato zip"
					},
					extensions : ["zip","cab"],
					imageClass : "zip",
					legendClass : "plugin-zip"
				},
				// REAL PLAYER
				"rp" : {
					altText : {
						"en_us" : "RealPlayer file",
						"es_us" : "Archivo de RealPlayer"
					},
					extensions : ["ram","rmm","ra","rax","rv","rvx","rm","rms"],
					imageClass : "rp",
					legendClass : "plugin-real"
				},
				// QUICK TIME
				"qt" : {
					altText : {
						"en_us" : "Apple QuickTime file",
						"es_us" : "Archivo de Apple QuickTime"
					},
					extensions : ["mov","m4v","qt"],
					imageClass : "qt",
					legendClass : "plugin-qt"
				},
				// EBOOK
				"ebook" : {
					altText : {
						"en_us" : "eBook file",
						"es_us" : "Archivo de eBook"
					},
					extensions : ["epub","mobi","azw","iba","bbeb","prc"],
					imageClass : "ebook",
					legendClass : "plugin-epub"
				},
				// SAS
				"sas" : {
					altText : {
						"en_us" : "SAS file",
						"es_us" : "Archivo SAS"
					},
					extensions : ["sas"],
					imageClass : "sas",
					legendClass : "plugin-sas"
				},
				// RIS
				"ris" : {
					altText : {
						"en_us" : "RIS file",
						"es_us" : "Archivo RIS"
					},
					extensions : ["ris"],
					imageClass : "ris",
					legendClass : "plugin-ris"
				},
				// RIS
				"csv" : {
					altText : {
						"en_us" : "CSV file",
						"es_us" : "Archivo CSV"
					},
					extensions : ["csv"],
					imageClass : "csv",
					legendClass : "plugin-csv"
				},
				// STATA
				"stata" : {
					altText : {
						"en_us" : "stata file",
						"es_us" : "Archivo de stata"
					},
					extensions : ["dta","dct","gph","do"],
					imageClass : "stata",
					legendClass : "plugin-stata"
				},
				// SPSS
				"spss" : {
					altText : {
						"en_us" : "spss file",
						"es_us" : "Archivo de spss"
					},
					extensions : ["sav","sps","spv","spo"],
					imageClass : "spss",
					legendClass : "plugin-spss"
				}
			},
			cfgPointers : {},
			idxExtensions : [],
			globalExempt : {
				external : (function () {
					return $('html.noLinking, body.noLinking, html.no-linking, body.no-linking').length > 0;
				} ()),
				file : (function () {
					return $('html.noPlugins, body.noPlugins, html.no-plugins, body.no-plugins').length > 0;
				} ())
			},
			externalLinkClass : "tp-external-link-fix",
			externalTarget : "_self",
			fileTarget : "_blank"
		};

	var key, idx, aryExts, whiteListAddition = [], fileLinkFound = false;

	// CREATE CONFIGURATION POINTERS FOR FAST/EASY/EFFICIENT LOOKUP BY EXTENSION
	// LOOP FILE TYPE CONFIG
	for (key in objConfig.fileTypeConfig) {

		//console.log('Configuring file type cfgPointers for ' + key);
		aryExts = objConfig.fileTypeConfig[key].extensions;
		idx = aryExts.length;

		// LOOP EXTENSIONS
		while (idx--) {

			// MAKE A POINTER FOR THIS EXTENSION objConfig.cfgPointers[theCurrentFileExtension] = objConfig.fileTypeConfig[theCurrentFileTypeConfig]
			objConfig.cfgPointers[aryExts[idx]] = objConfig.fileTypeConfig[key];
			//console.log('Configured ' + objConfig.cfgPointers[aryExts[idx]]);
		}
	}

	var thisModule = this,
		jqLegend = $('#plugin-legend');

	// DEFINE INTERNAL METHODS
	thisModule._methods = {
		// METHOD TO DETERINE IF LINK IS EXTERNAL (BASED ON WHITELIST)
		isExternalLink : function (jqElement) {

			// GET ANCHOR HOST
			var strHost = jqElement[0].host;

			// IS GLOBAL EXEMPT IN PLACE OR IS HOST EMPTY?
			if (objConfig.globalExempt.external || !strHost.length) {

				// FLAG AS INTERNAL
				return false;
			}

			// NON EXEMPT, PROCESS
			var blnReturn, currPatt, strHost, pattIdx = objConfig.whiteListPatterns.length;
			while (pattIdx--) {

				// GET CURR MATCHER/PATTERN
				currPatt = objConfig.whiteListPatterns[pattIdx];

				// IS IT REGEX?
				if (currPatt instanceof RegExp) {

					// IF SO MATCH AGAINST HOST
					blnReturn = strHost.match(currPatt) != null;
				} else {

					// ELSE SEARCH FOR STRING IN HOST
					blnReturn = strHost.indexOf(currPatt) > -1;
				}

				// EXIT LOOP IF MATCH FOUND
				if (blnReturn) {

					// MATCH, LINK IS NOT EXTERNAL PER WHITELIST
					return false;
				}
			}

			//console.log('EXTERNAL HOST IS: ', strHost);

			// NO MATCH, LINK IS EXTERNAL
			return true;
		},
		// METHOD TO DETERMINE IF LINK IS EXEMPTED FROM EXTERNAL POLICY
		isExternalExempt : function (jqElement) {
			return jqElement.hasClass('no-link') || jqElement.hasClass('no-linking') || jqElement.hasClass('noLinking');
		},
		// METHOD TO APPLY EXTERNAL LINK STYLING
		applyExternalStyling : function(jqElement) {

			// REMOVE EXTERNAL CLASS IF IT EXISTS, UPDATE TARGET WITH CORRECT CLASS, APPEND EXTERNAL ANCHOR DIRECTLY AFTER THIS CURRENT ANCHOR
			jqElement.removeClass('external').addClass(objConfig.externalLinkClass).after(thisModule._templates.external);
		},
		// METHOD TO RETURN EXTENSION OF ANCHOR TARGET
		getTargetFileExtension : function (jqElement) {

			// IF EXTENSION OF FILE IS SUPPORTED (IN CONFIG, IT WILL BE RETURNED, ELSE FALSE WILL RETURN)

			// GET CURRENT FILE EXTENSION
			var href = jqElement[0].href,
				extension = href.split('?')[0].split('.');

			// DID WE FIND ONE?
			if (extension.length) {
				extension = extension[extension.length-1].split('#')[0];
				// CHECK POINTERS OBJECT FOR FILE TYPE (RETURN TRUE IF FOUND)
				if (objConfig.cfgPointers.hasOwnProperty(extension)) {
					return extension;
				}
			}

			return false;
		},
		// METHOD TO RETURN THE APPROPRIATE ALT TEXT BASED ON THE CURRENT LANGUAGE
		getAltText : function(objFileConfig) {
			var strLangCode = c.get('languageCode').replace('-','_');
			return objFileConfig.altText[strLangCode] || "";
		},
		// METHOD TO DETEMRINE IF LINK IS A FILE LINK (BASED ON FILE TYPE CONFIG)
		isFileLink : function (jqElement) {

			// IS GLOBAL EXEMPT IN PLACE?
			if (objConfig.globalExempt.file) {

				// FLAG AS INTERNAL
				return false;
			}

			// GLOBAL CHECK DONE, DETERMINE RESULT FROM FILE EXTENSION (FROM FILE BEING FOUND IN CONFIG)
			return thisModule._methods.getTargetFileExtension(jqElement);
		},
		// METHOD TO DETERMINE IF LINK IS EXEMPTED FROM FILE TYPE DISPLAY POLICY
		isFileExempt : function (jqElement) {
			return jqElement.hasClass('no-decoration') || jqElement.hasClass('noDecoration') || jqElement.hasClass('no-plugin')  || jqElement.hasClass('noPlugin');
		},
		// METHOD TO APPLY EXTERNAL LINK STYLING
		applyFileStyling : function(jqElement, extension) {

			// THIS IS MOSTLY PORTED CODE, AND "COULD" PROBABLY USE ANOTHER REVIEW FOR A BETTER WAY TO IMPLEMENT

			// LOCALS
			var objFileConfig = objConfig.cfgPointers[extension], 							// GET FILE TYPE CONFIG FROM EXTENSION PASSED IN
				anchorContent = jqElement.html().replace(/<!(?:--[\s\S]*?--\s*)?>\s*/g, ''),	// GET ANCHOR CONTENT, STRIP OUT ANY COMMENTS
				bracketPos = anchorContent.lastIndexOf('['),									// FIND OUT WHERE THE LOCATION OF THE '[' IS. IF NOT FOUND THE IMAGE WILL BE PLACED AT THE END.
				altText = thisModule._methods.getAltText(objFileConfig);					// GET ALT TEXT BASED ON CONFIG AND CURRENT PAGE LANGUAGE (FROM CDC CONSTANTS)

			// ADD REQUIRED CLASSES
			jqElement.addClass('nonHtml noDecoration plugin');

			// DIRECT PORT OVER: Replace the inner HTML with the image included.
			if (bracketPos === -1) {
				if (jqElement.hasClass("noIcon")) {
					jqElement.removeClass('nonHtml').html('<span class="tp-label">' + anchorContent.trim() + '</span>');
				} else {
					jqElement.html([
						'<span class="tp-label">' + anchorContent.trim() + '</span>',
						'<span class="sprite-16-' + objFileConfig.imageClass + '" alt="' + altText + '">' + '</span>'
					].join(''));
				}
			} else {
				jqElement.html([
					'<span class="tp-label">' + anchorContent.substring(0, bracketPos).trim() + '</span>',
					'<span class="tp-size"><span class="sprite-16-' + objFileConfig.imageClass + '" alt="' + altText + '"></span>' + anchorContent.substring(bracketPos),
					'</span>',
				].join(''));
			}

			// DIRECT PORT OVER: Turn on the corresponding list item in the legend.
			$('li.' + objFileConfig.legendClass, jqLegend).addClass('pluginOn');

			// SIMPLE MECHANISM TO CALL LGEND SHOW ONLY ONCE
			if (!blnLegendShown) {
				var blnLegendShown = true;
				jqLegend.show();
			}
		},
		// APPLY FILE AND EXTERNAL LINK POLICIES TO AN ELEMENT
		process : function (jqElement) {

			// CREATE RETURN OBJECT
			var objReturn = {
				processed : true,
				external : {
					match : thisModule._methods.isExternalLink.call(this, jqElement),
					exempt : false
				},
				file : {
					match : thisModule._methods.isFileLink.call(this, jqElement),
					exempt : false
				}
			};

			// IS THIS AN EXTERNAL LINK
			if (objReturn.external.match) {

				// ALWAYS (DECORATION EXEMPT OR NOT) SET THE TARGET APPROPRIATELY
				jqElement.attr({target: objConfig.externalTarget});

				// THEN CHECK FOR EXEMPTION
				objReturn.external.exempt = thisModule._methods.isExternalExempt.call(this, jqElement);

				// IS THE EXTERNAL LINK EXEMPT?
				if (!objReturn.external.exempt) {

					// NO, APPLY STYLES
					thisModule._methods.applyExternalStyling(jqElement);
				}
			}

			// IS THIS A FILE LINK?
			if (objReturn.file.match) {

				// ALWAYS (DECORATION EXEMPT OR NOT) SET THE TARGET APPROPRIATELY
				jqElement.attr('target', objConfig.fileTarget);

				// THEN CHECK FOR DECORATION EXEMPTION
				objReturn.file.exempt = thisModule._methods.isFileExempt.call(this, jqElement);

				// IS THE FILE LINK EXEMPT?
				if (!objReturn.file.exempt) {

					// NO, APPLY STYLES
					thisModule._methods.applyFileStyling(jqElement, objReturn.file.match);
				}
			}

			// RETURN RESULTS
			return objReturn;
		}
	};

	// DEFINE TEMPLATES
	thisModule._templates = {
		external : ['<a href="' + c.get('externalLink') + '" class="external" title="' + c.get('externalLinkAltText') + '" aria-label="' + c.get('externalLinkAltText') + '"></a>'].join(''),
		file :  ""// TBD IF THIS CAN BE USED
	};

	// DEFAULT GLOBAL WHITELIST FLAG
	var globalWhiteListAdded = false;

	return {

		init : function (fctCallback) {

			// FORCE THIS CALL TO THE END OF THE JS QUEUE
			setTimeout(function() {

				// HAS THE GLOBAL WHITELIST BEEN HANDLED?
				if (!globalWhiteListAdded) {
					if (CDC.Global && CDC.Global.variables) {
						// CONCAT BUILT IN AND GLOBAL WHITELIST
						objConfig.whiteListPatterns = objConfig.whiteListPatterns.concat(objConfig.whiteListPatterns, CDC.Global.variables.domainsToIgnoreExternalLink);

						// UPDATE GLOBAL WHITELIST FLAG
						globalWhiteListAdded = true;
					}
				}

				start = new Date().getTime();

				var whiteListEntry, jqCurrent, jqTargets, idx;

				idx = whiteListAddition.length

				// ADD ANY NEW WHITELIST ENTRIES BEFORE PROCESSING
				if (idx) {
					while (idx--) {
						whiteListEntry = whiteListAddition[idx];
						if (whiteListEntry && objConfig.whiteListPatterns.indexOf(whiteListEntry) == -1) {
							objConfig.whiteListPatterns.push(whiteListEntry);
						}
					}
				}

				// PROCESS ALL NEW ANCHORS
				jqTargets = $("#content a:not('.tp-link-policy')", document.body);
				for (idx = 0; idx < jqTargets.length; idx++) {

					// FLAG AS PROCESSED - SO WE DONT BOTHER WITH THIS AGAIN ON ADDITIONAL CALLS
					jqCurrent = $(jqTargets[idx]).addClass('tp-link-policy');

					// ARE EITHER OF OUR POLICY CHECKS REQUIRED?
					if (!objConfig.globalExempt.external || !objConfig.globalExempt.file) {

						// YES, EXECUTE CHECKS
						jQuery.data(jqCurrent, 'policy-data', thisModule._methods.process(jqCurrent));
					}
				}

				// DEBUG EXECUTION TIME TRACKER
				if (debug) {
					var end = new Date().getTime();
					var time = end - start;
					console.log('Execution time: ', time);
				}

				// EXECUTE CALLBACK IF PASSED
				if (typeof(fctCallback) == 'function') {
					fctCallback.call(this);
				}

			}, 0);
		},
		addWhiteListEntry : function (newEntry) {
			if (newEntry) {
				whiteListAddition.push(newEntry);
			}
		},
		processAnchor : thisModule._methods.process,
		isExternalLink : thisModule._methods.isExternalLink,
	};

} (jQuery, window, _, CDC.Global, CDC.Constants));

// BACKWARD COMPATIBILITY MAPPINGS FOR V1 REFERENCES TO policy.js FRAMEWORK
CDC.Policy.External = CDC.Policy.External || (function ($, w, _, g, c) {
	return {
		init : function () {
			CDC.Policy.Links.init();
		},
		isExternal: function (href) {
			var jqElement = $('<a/>').attr('href', href);
			return thisModule._methods.isExternalLink(jqElement);
		},
		addExternalLinking: function (jqElement) {
			CDC.Policy.Links.processAnchor(jqElement);
		},
		// A public method that can be used to add entries to the global white list.
		addWhiteListEntry: function (pattern, isRegularExpression) {
			CDC.Policy.Links.addWhiteListEntry(pattern);
		}
	};
} (jQuery, window, _, CDC.Global, CDC.Constants));

CDC.Policy.Documents = CDC.Policy.Documents || (function ($, w, _, g, c) {
	return {
		init : function () {
			window.CDC.Policy.Links.init();
		},
		updateAnchorIcon : function (jqElement) {
			CDC.Policy.Links.processAnchor(jqElement);
		}
	};
} (jQuery, window, _, CDC.Global, CDC.Constants));