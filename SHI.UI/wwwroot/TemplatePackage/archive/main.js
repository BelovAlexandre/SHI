( function() {
	var head = document.getElementsByTagName( 'head' )[0];
	var meta = document.getElementsByTagName( 'meta' );
	var linkBase = "";
	var tpVersion = ( function() {
		for ( var i = 0; i < meta.length; i++ ) {
			if ( "cdc:template_version" === meta[i].getAttribute( 'property' ) ) { //4x or 3x
				return meta[i].getAttribute( 'content' );
			}

			if ( "template.version" === meta[i].getAttribute( 'name' ) ) { //Other TP Versions
				return meta[i].getAttribute( 'content' );
			}
		}
		return "1"; //default to A (or 1x)
	} )();

	//Load functions and styles
	if ( "2" > tpVersion ) {
		linkBase = "1x";
	}
	if ( "2" <= tpVersion && "3" > tpVersion ) {
		linkBase = "2x";
	}
	if ( "3" <= tpVersion && "4" > tpVersion ) {
		linkBase = "3x";
	}
	if ( "4" <= tpVersion ) {
		linkBase = "4x";
	}

	//Disable nav render.  Can't do this in version specific file b/c in some cases nav will have already rendered
	if ( "3" > tpVersion ) {
		if ( 'undefined' === window.CDC ) {
			window.CDC = {};
		}
		window.CDC.LeftNav = function( ulTagId, parentUrl, showSiblings, showChildren, showFourthLevel, pageTitleTagId ) {};
		window.CDC.LeftNav.prototype = {
			render: function() {}
		};
	}

	//Create & Append Child Scripts
	var tpscript = document.createElement( 'script' );
	tpscript.setAttribute( 'type', 'text/javascript' );
	tpscript.setAttribute( 'src', '/TemplatePackage/archive/' + linkBase + '/' + linkBase + ".js" );

	var maincss = document.createElement( 'link' );
	maincss.setAttribute( 'rel', 'stylesheet' );
	maincss.setAttribute( 'type', 'text/css' );
	maincss.setAttribute( 'href', '/TemplatePackage/archive/main.css' );

	var tpstyle = document.createElement( 'link' );
	tpstyle.setAttribute( 'rel', 'stylesheet' );
	tpstyle.setAttribute( 'type', 'text/css' );
	tpstyle.setAttribute( 'href', '/TemplatePackage/archive/' + linkBase + '/' + linkBase + ".css" );

	head.appendChild( tpscript );
	head.appendChild( maincss );
	head.appendChild( tpstyle );

	//Prevent Certain User Actions
	window.oncopy =         function( e ) {
		e.preventDefault();
	}; //no copy->paste
	window.onchange =       function( e ) {
		e.preventDefault();
	}; //prevent other changes
	// window.oncontextmenu =  function(e){ e.preventDefault(); } //no copy->paste
	window.ondrag =         function( e ) {
		e.preventDefault();
	}; //no drag-and-drop images, text, etc
	window.oninput =        function( e ) {
		e.preventDefault();
	}; //forms
	window.onpaste =        function( e ) {
		e.preventDefault();
	}; //forms
	window.onsubmit =       function( e ) {
		e.preventDefault();
	}; //forms
	window.onsearch =       function( e ) {
		e.preventDefault();
	}; //forms
	window.onselect =       function( e ) {
		e.preventDefault();
	}; //forms
	window.onkeypress =     function( e ) {
		e.preventDefault();
	}; //intended for copy->paste
} )();
