{

  // This is the source file for the MMWR metrics code - DO NOT REFERENCE THIS DIRECTLY. Reference the babel-ified and minified file that is titled mmwr_metrics.min.js also in this folder. To edit it, download this file and make changes then run manually through Babel and replace the mmwr_metrics.min.js file.

  // Class that generates widget type based on parameter provided on the page.
  const mmwrMetrics = class {
    constructor(type, index) {

      var a = document.createElement("a");

      a.href = location.href;

      const jsonhost = "https://www.cdc.gov/SocialMedia/JournalMetrics/";

      const jsonpath = jsonhost + a.pathname.split(".")[0] + ".json";

      switch (type) {
        case 'article':
          this.loadArticle(index, jsonpath);
          break;
        case 'tabs':
          this.loadTabs('full', index);
          break;
        case 'mini-tabs':
          this.loadTabs('mini', index);
          break;
        case 'scopus':
          this.loadScopus(index, jsonpath);
          break;
        default:
          // Unlikely this will be triggered, but just in case there's a typo.
          console.log(`The MMWR Bibliometric style specified is invalid. Valid options are 'tabs', 'mini-tabs', 'article' or 'scopus'. No widget was loaded.`);
      }
    }

    loadTabs(mode, index) {
      var target = `div[data-widget-num=${index}]`
          , mostViewed30Data = 'https://www.cdc.gov/SocialMedia/JournalMetrics/MMWR/mmwr_mostviewed90.json'
          , mostViewed365Data = 'https://www.cdc.gov/SocialMedia/JournalMetrics/MMWR/mmwr_mostviewed365.json'
          , mostAltMetricData = 'https://www.cdc.gov/SocialMedia/JournalMetrics/MMWR/mmwr_mostaltmetricactivity365.json'
          , mostAltMetric180Data = 'https://www.cdc.gov/SocialMedia/JournalMetrics/MMWR/mmwr_mostaltmetricactivity90.json'
          , mostDownloaded30Data = 'https://www.cdc.gov/SocialMedia/JournalMetrics/MMWR/mmwr_mostdownloaded90.json'
          , mostDownloaded365Data = 'https://www.cdc.gov/SocialMedia/JournalMetrics/MMWR/mmwr_mostdownloaded365.json'
          , mostCitedData = 'https://www.cdc.gov/SocialMedia/JournalMetrics/MMWR/mmwr_mostcited.json'
          , timePeriod = 'Past 3 months'
          , limit = 10
          , targetid = 'mmwr_widget'
          , trendsUrl = '/mmwr/mmwr_trends.html';
      // MMWR trends page

      var cited = false
          , altmetric = false
          , tabtemplate = `<div id="accordionTabs">

      	  <div id="tabContent" class="tabs-module">
      	    <ul class="nav nav-tabs" role="tablist">
      	        <li class="nav-item">
      	          <a class="nav-link active" data-toggle="tab" href="#most-viewed" role="tab">Most Viewed</a>
      	        </li>
      	        <li class="nav-item">
      	          <a class="nav-link" data-toggle="tab" href="#most-cited" role="tab">Most Cited</a>
      	        </li>
      	        <li class="nav-item">
      	          <a class="nav-link" data-toggle="tab" href="#most-attention" role="tab">Most Attention</a>
      	        </li>
      	    </ul>

      	    <!-- Tab panes -->
      	    <div class="tab-content">
      	      <div class="tab-pane active" id="most-viewed" role="tabpanel">
      	        <h4>Top 10 Most Viewed</h4>
      	        <p>Views are the number of times an MMWR article has been viewed over a certain time period. This metric is the sum of "page views" which are web page views, and "PDF downloads" which are views of the PDF version.</p>
      	        <div class="timePeriod">
      						<h6 class="open d-inline">Time Period Published</h6>
      						<div class="pl-2 align-middle btn-group btn-group-toggle" data-toggle="buttons">
                    <label class="btn btn-sm btn-secondary viewed_last_30 active">
                      <input type="radio" name="options"autocomplete="off" checked> ${timePeriod}
                    </label>
                    <label class="btn btn-sm btn-secondary viewed_last_year">
                      <input type="radio" name="options" autocomplete="off"> Past Year
                    </label>
                  </div>
      					</div>
      					<div class="border-top my-3"></div>
      					<div id="viewedLast30">
      	            <h5>Most viewed reports published in the past 3 months</h5>
      					</div>
      	        <div id="viewedLastYear" class="d-none">
      	            <h5>Past Year</h5>
      					</div>
      	      </div>
      	      <div class="tab-pane" id="most-cited" role="tabpanel">
      	        <h4>Top 10 Most Cited</h4>
      	        <div>
      	            <b>Top citations of reports published since January 2016</b>
      							<div class="border-top mt-2 mb-3"></div>
      	            <div id="viewedMostCited"></div>
      	        </div>
      	      </div>
      	      <div class="tab-pane" id="most-attention" role="tabpanel">
      	        <h4>Top 10 Altmetric Attention Score</h4>
      	        <p>The Altmetric attention score measures attention from social media sites, blogs and other sources captured by Altmetric, a system that tracks attention an article receives.</p>
      	        <div>
      	            <b>Time Period</b>: Past 3 months
      							<div class="border-top mt-2 mb-3"></div>
      	            <div id="viewedMostAltmetric"></div>
      	        </div>
      	      </div>
      	    </div>

      	  </div>

      	</div>`
          , minitabtemplate = `<div id="accordionTabs">

      	  <div id="tabContent" class="tabs-module">
      	    <ul class="nav nav-tabs small" role="tablist">
      	        <li class="nav-item">
      	          <a class="nav-link active" data-toggle="tab" href="#most-viewed" role="tab">Most Viewed</a>
      	        </li>
      	        <li class="nav-item">
      	          <a class="nav-link" data-toggle="tab" href="#most-cited" role="tab">Most Cited</a>
      	        </li>
      	        <li class="nav-item">
      	          <a class="nav-link" data-toggle="tab" href="#most-attention" role="tab">Most Attention</a>
      	        </li>
      	    </ul>

      	    <!-- Tab panes -->
      	    <div class="tab-content">
      	      <div class="tab-pane active" id="most-viewed" role="tabpanel">
      	        <div id="viewedLast30">
      	          <h5>${timePeriod}</h5>
      						<div class="border-top mt-2 mb-3"></div>
      	        </div>
      	      </div>
      	      <div class="tab-pane" id="most-cited" role="tabpanel">
      	        <div id="viewedMostCited">
      	            <h5>${timePeriod}</h5>
      							<div class="border-top mt-2 mb-3"></div>
      	        </div>
      	      </div>
      	      <div class="tab-pane" id="most-attention" role="tabpanel">
      	        <div id="viewedMostAltmetric">
      	          <h5>${timePeriod}</h5>
      						<div class="border-top mt-2 mb-2"></div>
      	        </div>
      	      </div>
      	    </div>

      	  </div>

      	</div>
      	<div class="text-right mt-3">
      		<a href="${trendsUrl}" class="btn btn-primary btn-sm" role="button">More MMWR Trends</a>
      	</div>`;

      if (mode === 'mini') {
        $(target).append(minitabtemplate);
        limit = 3;
      } else {
        $(target).append(tabtemplate);
        // Load all year data for full metric widget
        getTheDatas(mostViewed365Data, '#viewedLastYear', mostViewed, limit);
      }

      // Load all three tabs with data
      getTheDatas(mostCitedData, '#viewedMostCited', mostCited, limit);
      getTheDatas(mostViewed30Data, '#viewedLast30', mostViewed, limit);
      getTheDatas(mostAltMetric180Data, '#viewedMostAltmetric', mostAltmetric, limit);

      // Switching views
      $('.viewed_last_30, .viewed_last_year').on("click", function() {
        if( $(this).hasClass('active') ) return;

        $("#viewedLastYear, #viewedLast30").toggleClass('d-none');
      });

      function getTheDatas(url, target, cb, limit) {
        $.getJSON(url, function(data) {
          cb(data, target, limit - 1);
        });
      }

      function mostViewed(data, target, limit) {
        var items = [];
        $.each(data.ArticleList, function(key, val) {
          items.push('<li id="' + key + '"><a href="' + val.URL + '" target="_blank" rel="noreferrer noopener">' + $('<textarea />').html(val.articleTitle).text() + '</a><br />' + val.MetricsByPeriod["0"].Views.count.toLocaleString() + ' Views</li>');
          return key < limit;
        });
        $('<ol/>', {
          'class': 'pl-3',
          html: items.join('')
        }).appendTo(target);
      }

      function mostCited(data, target, limit) {
        var items = [];
        $.each(data.ArticleList, function(key, val) {
          items.push('<li id="' + key + '"><a href="' + val.URL + '" target="_blank" rel="noreferrer noopener">' + $('<textarea />').html(val.articleTitle).text() + '</a><br />' + val.MetricsByPeriod["0"].Citations.count.toLocaleString() + ' Citations</li>');
          return key < limit;
        });
        $('<ol/>', {
          'class': 'pl-3',
          html: items.join('')
        }).appendTo(target);
      }
      // the altmetric for the small widget doesn't have the donut, so, yeah.
      function mostAltmetric(data, target, limit) {
        var items = []
            , idx = 0;
        $.each(data.ArticleList, function(key, val) {
          if (val.AltMetricScore > 0) {
            if (limit === 9) {
              items.push('<li id="' + key + '">' + getDonut(val.MetricsByPeriod, Math.round(val.AltMetricScore).toLocaleString()) + '<a style="display: inline-block; max-width: 500px;" href="' + val.URL + '" target="_blank" rel="noreferrer noopener">' + $('<textarea />').html(val.articleTitle).text() + '</a></li>');
            } else {

              items.push('<li id="' + key + '"><a href="' + val.URL + '" target="_blank" rel="noreferrer noopener">' + $('<textarea />').html(val.articleTitle).text() + '</a><br />' + Math.round(val.AltMetricScore).toLocaleString() + ' Altmetric Attention</li>');
            }
            idx++;

          }
          return idx <= limit;
        });
        $('<ul/>', {
          'class': 'block-list',
          'style': 'margin: 0; padding: 0;',
          html: items.join('')
        }).appendTo(target);
      }

      function getDonut(data, score) {
        return '<img alt="ALT_TEXT" src="https://badges.altmetric.com/?size=64&amp;score=' + score + '&amp;types=ttttmmff" width="64px" height="64px" style="border:0; max-width: none;margin: 0 10px 10px 0; vertical-align: top;">';
        if (data['0']) {
          var d = data['0']
              , nc = 0
              , tc = 0
              , fc = 0
              , total = 0
              , types = '';
          if (d.NewsCount) {
            nc = data['0'].NewsCount.count;
            // (Math.round( (fc / total) * 100 ) / 12.5).toFixed(1)
          }
          if (d.TwitterCount) {
            tc = data['0'].TwitterCount.count;
          }
          if (d.FacebookCount) {
            fc = data['0'].FacebookCount.count;
          }
          total = nc + tc + fc;
          if (total === 0) {
            return '<img alt="ALT_TEXT" src="https://badges.altmetric.com/?size=64&amp;score=' + score + '&amp;types=tttttttt" width="64px" height="64px" style="border:0; max-width: none;margin: 0 10px 10px 0; vertical-align: top;">';
          }
          var nco = toFixed(nc, total);
          var tco = toFixed(tc, total);
          var fco = toFixed(fc, total);
          for (var i = 0; i < tco; i++) {
            types += 't';
          }
          for (var i = 0; i < nco; i++) {
            types += 'm';
          }
          for (var i = 0; i < fco; i++) {
            types += 'f';
          }
          return '<img alt="ALT_TEXT" src="https://badges.altmetric.com/?size=64&amp;score=' + score + '&amp;types=' + types + '" width="64px" height="64px" style="border:0; max-width: none;margin: 0 10px 10px 0;">';
        }
      }

      function toFixed(val, total) {
        var retval = Math.round(Math.round((val / total) * 100) / 12.5).toFixed(1);
        return retval < 2 ? 1 : retval;
      }
    }

    loadArticle(index, jsonpath) {
      var a = document.createElement("a");
      a.href = location.href;

      var dates30 = ["x"],
          counts30 = ["dates"],
          dates360 = ["x"],
          counts360 = ["dates"],
          details = [],
          target = ".body-wrapper",
          modalmarkup = `<div class="modal fade" id="articleMetricModal" tabindex="-1" role="dialog" aria-labelledby="articleMetricModal" aria-hidden="true">
      <div class="modal-dialog modal-lg" role="document">
        <div class="modal-content">
          <div class="modal-header">
      			<h5 class="modal-title">Metric Details</h5>
      			<button type="button" class="close rounded-circle" data-dismiss="modal" aria-label="Close">
      				<span class="sr-only">Close</span>
      				<svg style="width:24px;height:24px" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink">
      					<path class="fill-w" d="M19,6.41L17.59,5L12,10.59L6.41,5L5,6.41L10.59,12L5,17.59L6.41,19L12,13.41L17.59,19L19,17.59L13.41,12L19,6.41Z"></path>
      				</svg>
      			</button>
      		</div>
          <div class="modal-body">
            <h4 class="open">Views</h4>
            <p>View data is collected and posted time period. Page views include both html and pdf views of an article.</p>
            <div class="card">
            	<div class="card-header bg-primary text-white">
            		Views since publication
            	</div>
            	<div class="card-body">
            		<div class="card-text">
                  <ul class="block-list p-0">
                    <li>Page Views:<span style="margin-left:4px;" class=mmwr_page_views></span></li>
                    <li>Page Downloads:<span style="margin-left:4px;" class=mmwr_downloads></span></li>
                    <li><strong>Total Views:<span style="margin-left:4px;" class=mmwr_total_views></span></strong></li>
                  </ul>
                </div>
            	</div>
            </div>
            <div class="mt-3 mb-3"></div>
            <div class="card charts">
            	<div class="card-header bg-primary text-white">
            		View Activity
            	</div>
            	<div class="card-body">
            		<div class="card-text text-center">
                  <div class="btn-group btn-group-toggle mb-2" data-toggle="buttons">
                    <label class="btn btn-sm btn-secondary 30_days_chart active">
                      <input type="radio" name="options" checked> First 30 Days
                    </label>
                    <label class="btn btn-sm btn-secondary 360_days_chart">
                      <input type="radio" name="options"> Total Views
                    </label>
                  </div>
                  <div class="chart" id="chart30"></div>
                  <div class="chart d-none" id="chart360"></div>
                </div>
            	</div>
            </div>
            <h4 class="mt-4 open">Citations: <span class=mmwr_citations></span></h4>
            <div class="border-top mt-3 mb-3"></div>
            <div class="col-12 p-0">
              <h4 class="mt-3 open">Altmetrics</h4>
              <div class="col-lg-4 float-left">
                <div class="altmetric-embed" data-badge-details="right" data-badge-type="donut" data-condensed="true" data-hide-no-mentions="true" data-link-target="_blank" rel="noreferrer noopener"></div>
                <em class="small mt-3 d-block">Click a source for Altmetric details</em>
              </div>
              <div class="col-lg-8 float-right">
                <h5 class="open mt-0"><strong>What is the Altmetric Attention Score?</strong></h5>
                <p>The Altmetric Attention Score for a research output provides an indicator of the amount of attention that it has received. The score is derived from an automated algorithm, and represents a weighted count of the amount of attention Altmetric picked up for a research output.</p>
              </div>
            </div>
          </div>
          <div class="modal-footer">
            <button type="button" class="btn btn-primary" data-dismiss="modal">Close</button>
          </div>
        </div>
      </div>
    </div>`,
          styles = '';

      $(function() {
        void 0 !== $('link[rel="canonical"]').attr("href") ? ($("<style>" + styles + "</style>").appendTo(document.head),
                $(target).append(modalmarkup),
                $('.30_days_chart, .360_days_chart').on("click", function() {
                  if( $(this).hasClass('active') ) return;

                  $("#chart360, #chart30").toggleClass('d-none');
                }),
                $.ajax({
                  url: jsonpath,
                  dataType: 'json',
                  timeout: 5000,
                  success: function(t) {
                    $("#page-title").html(document.title || $("<textarea />").html(t.Title).text()),
                        details[0] = t.metricsperiods[0].metrics[0].details,
                        details[1] = t.metricsperiods[1].metrics[0].details;
                    for (e = 0; e < details[0].length; e++)
                      dates30.push(new Date(details[0][e].metricname)),
                          counts30.push(details[0][e].count);
                    for (var e = 0; e < details[1].length; e++)
                      dates360.push(new Date(details[1][e].metricname)),
                          counts360.push(details[1][e].count);
                    $(".mmwr_page_views").text((t.metricsperiods[1].metrics[0].count).toLocaleString()),
                        $(".mmwr_downloads").text((t.metricsperiods[1].metrics[1].count).toLocaleString()),
                        $(".mmwr_citations").text((t.metricsperiods[1].metrics[2].count).toLocaleString()),
                        $(".mmwr_total_views").text((t.metricsperiods[1].metrics[0].count + t.metricsperiods[1].metrics[1].count).toLocaleString())

                    // When modal is opened, generate charts
                    $('#articleMetricModal').on('shown.bs.modal', function (e) {
                      // Only generate charts on first modal load
                      if( !$('#chart30 svg').length ) {
                        c3.generate({
                          bindto: "#chart30",
                          data: {
                            x: "x",
                            columns: [dates30, counts30]
                          },
                          axis: {
                            x: {
                              type: "timeseries",
                              tick: {
                                format: "%b %d, %Y"
                              }
                            }
                          },
                          legend: {
                            show: !1
                          }
                        }),
                            c3.generate({
                              bindto: "#chart360",
                              data: {
                                x: "x",
                                columns: [dates360, counts360]
                              },
                              axis: {
                                x: {
                                  type: "timeseries",
                                  tick: {
                                    format: "%b %d, %Y"
                                  }
                                }
                              },
                              legend: {
                                show: !1
                              }
                            });
                      }

                      _altmetric_embed_init();
                    });
                  },
                  error: function(jqXHR, textStatus, errorThrown) {
                    if(jqXHR.status == '404') {
                      $('div[data-mmwr-metrics="article"] > .card-body > .text-left').html( "" )}
                  }
                })
        ) : console.error("Canonical link not defined") } );
    }

    loadScopus(index, jsonpath) {

      $(function() {
        $.ajax({
          url: jsonpath,
          dataType: 'json',
          timeout: 5000,
          success: function(t) {
            const citationCount = t.metricsperiods[1].metrics[2].count;

            let citationText = `citations`;

            if( t.ScopusRecordUrl && t.ScopusRecordUrl.length > 0 ) {
              citationText = `<a href="${t.ScopusRecordUrl}" title="External Link">citations</a><a href="${t.ScopusRecordUrl}" title="External Link"><span class="sr-only">External Link</span><svg class="icon x16" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink"><use xlink:href="#ext"></use></svg></a>`;
            }

            const scopusMarkup = `<div class="card mb-3">
                                      <div class="card-body bg-white">
                                        <h3 class="d-inline font-weight-bold">${citationCount}</h3>
                                        <p class="m-0 pb-3 d-inline-block">${citationText} of this article</p>
                                        <p class="m-0 small"><em>MMWR Journal Metrics on <a href="https://www.scopus.com/sourceid/19434">Scopus</a><a href="https://www.scopus.com/sourceid/19434" title="External Link"><span class="sr-only">External Link</span><svg class="icon x16" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink"><use xlink:href="#ext"></use></svg></em></a></p>
                                      </div>
                                    </div>`;

            const scopusEl = document.querySelector(`div[data-mmwr-metrics="scopus"]`);

            scopusEl.innerHTML = scopusMarkup;

          },
          error: function(jqXHR, textStatus, errorThrown) {
            let scopusMarkup = `<div class="card mb-3">
                    <div class="card-body bg-white">
                      <p class="m-0 pb-2 d-inline-block">No citation data found.</p>
                    </div>
                  </div>`;

            const scopusEl = document.querySelector(`div[data-mmwr-metrics="scopus"]`);

            scopusEl.innerHTML = scopusMarkup;
          }
        });
      });

    }

  }

  document.addEventListener('DOMContentLoaded', function() {
    // Checks for all bibliometrics code on the page
    const metricsElement = document.querySelectorAll('div[data-mmwr-metrics]');

    // Loop through metricsElement. This handles one or multiple widgets per page.
    // Using old `for` loop style because IE11 doesn't support forEach for Node Lists.
    for (let i = 0; i < metricsElement.length; ++i) {
      const el = metricsElement[i];

      el.setAttribute('data-widget-num', i);

      new mmwrMetrics( el.dataset.mmwrMetrics, i );
    }
  });

}