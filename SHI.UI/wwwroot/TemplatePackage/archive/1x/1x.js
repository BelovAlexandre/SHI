(function(){
    window.onload = function() {
        var body = document.getElementsByTagName('body')[0];

        //Create Archive Header & Footer
        var archiveHeader = document.createElement('div');
        archiveHeader.setAttribute('class','archive-header-container');
        archiveHeader.innerHTML = 
        "<div id='archive-header'>" +
            "<div class='archive-cdc-logo'>" +
                "<a href='https://www.cdc.gov' aria-label='www.cdc.gov' title='www.cdc.gov'><img src='/TemplatePackage/archive/assets/cdc.jpg' alt='CDC Logo'></a>" + 
            "</div>" +
            "<div id='archive-tag' class='h4'>CDC Web Archive</div>" +
            "<div class='content'>" +
                "<p class='h6'>This web page is archived for historical purposes and is no longer being updated. Please go to CDC Home or use the A-Z Index or Search for more recent information.</p>" +
            "</div>" +
        "</div>" +
        "<div id='archive-subheader'>" +
            "<a title='www.cdc.gov' href='https://www.cdc.gov'>CDC Home</a>" +
            "<div class='buttons-right'>" +
                "<a aria-label='Navigate to CDC Search' title='Navigate to CDC Search' href='https://search.cdc.gov/search/?query='>Search</a>" +
                "<a aria-label='Navigate to CDC A-Z Index' title='Navigate to CDC A-Z Index' href='https://www.cdc.gov/az/a.html?CDC_AA_refVal=https%3A%2F%2Fwww.cdc.gov%2Faz%2Findex.html'>A-Z Index</a>" +
            "</div>" +
        "</div>";
        
        var archiveFooter = document.createElement('div');
        archiveFooter.setAttribute('id','archive-footer');
        archiveFooter.innerHTML = 
            "<ul>"
                + "<li><a aria-label='About the CDC' title='About the CDC' href='https://www.cdc.gov/about/default.htm'>About CDC</a></li>"
                + "<li><a aria-label='Privacy Policy' title='Privacy Policy' href='https://www.cdc.gov/Other/policies.html'>Privacy</a></li>"
                + "<li><a aria-label='Freedom of Information Act' title='Freedom of Information Act' href='https://www.cdc.gov/od/foia'>FOIA</a></li>"
                + "<li><a aria-label='U.S. DHS' title='U.S. DHS' href='https://www.hhs.gov/'>U.S. Department of Health &amp; Human Services</a></li>"
                + "<li><a aria-label='U.S. HHS' title='U.S. HHS' href='https://www.hhs.gov/open/'>HHS/Open</a></li>"
                + "<li><a aria-label='usa.gov' title='usa.gov' href='https://www.usa.gov/'>USA.gov</a></li>"
                + "<li><a aria-label='CDC Website Exit Disclaimer' title='CDC Website Exit Disclaimer' href='https://www.cdc.gov/Other/disclaimer.html'>CDC Website Exit Disclaimer</a></li>"
            + "</ul>";

        //Modifier Scripts

        var lastReviewed = document.getElementsByClassName('last-reviewed');
        if(lastReviewed && lastReviewed.length > 0) {
            for(var i=0; i<lastReviewed.length; i++){
                if(i===0 && !lastReviewed[i].innerHTML.indexOf('(archived document)') > -1){
                    lastReviewed[i].innerHTML = lastReviewed[i].innerHTML + ' (archived document)';
                } else {
                    lastReviewed[i].setAttribute('style','display:none;');
                }
            }
        } else { //For Different Footers
            var courseFooter = document.getElementById('courseFooter');
            var dateStamp = document.getElementById('datestamp');
            var table1 = document.getElementById('table1');
            
            if(courseFooter) {
                lastReviewed = document.createElement('span');
                lastReviewed.classList = 'last-reviewed';
                lastReviewed.innerHTML = '(archived document)';
                courseFooter.appendChild(lastReviewed);
            } else {
                if(dateStamp) {
                    lastReviewed = document.createElement('li');
                    lastReviewed.classList = 'last-reviewed';
                    lastReviewed.innerHTML = '(archived document)';
                    dateStamp.insertAdjacentElement('afterbegin', lastReviewed);
                } else {
                    if(table1) {
                        lastReviewed = document.createElement('p');
                        lastReviewed.classList = 'last-reviewed';
                        lastReviewed.innerHTML = '(archived document)';
                        table1.insertAdjacentElement('afterbegin', lastReviewed);
                    }
                }
            }
        }

        //Insert Headrer & Footer
        if(!document.getElementById('wrapper')){ //if not TP A or other recognized TP
            var bodyHtml = body.innerHTML;
            body.innerHTML = "<div id='generalWrapper'>"+bodyHtml+"</div>";
        };
        body.insertAdjacentElement('afterbegin',archiveHeader);
        var archiveHeaderOffset = archiveHeader.offsetHeight;
        body.innerHTML = "<div id='archive-container'>"+body.innerHTML+"</div>";
        document.getElementById('archive-container').setAttribute('style','margin-top:'+ archiveHeaderOffset + 'px;');
        body.appendChild(archiveFooter);
    }
})();