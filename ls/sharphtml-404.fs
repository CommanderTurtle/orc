module LooseScrew.N404Html

open Giraffe.ViewEngine

let page =
    html [ _lang "en" ] [
        head [] [
            meta [ attr "charset" "UTF-8" ]
            meta [ attr "name" "viewport"; attr "content" "width=device-width, initial-scale=1.0" ]
            title [] [
                str "Loose Screw LLC — redirecting"
            ]
            meta [ attr "name" "robots"; attr "content" "noindex" ]
            script [] [
                    rawText ("""/* GitHub Pages has no SPA fallback: a refresh on /terms or /ticket lands
         here instead of on the app. Hand the exact path to the app shell, which
         restores it before React Router reads the URL. The shell is addressed as
         /index.html — a file that always exists — so this page can never bounce
         into itself when the bare "/" is also a miss. */
      var carried = new URLSearchParams(location.search).get('__route') || ''
      var path = carried.charAt(0) === '/' ? carried : location.pathname + location.search + location.hash
      var target = '/index.html?__route=' + encodeURIComponent(path)
      location.replace(target)""")
            ]
        ]
        body [ attr "style" "margin: 0; font-family: system-ui, sans-serif; background: #f8f7f3; color: #24221e" ] [
            p [ attr "style" "max-width: 34rem; margin: 6rem auto; padding: 0 1.5rem; line-height: 1.6" ] [
                str "Sending you to"
                a [ _id "go"; _href "/"; attr "style" "color: #0284c7" ] [
                    str "loosescrew.org"
                ]
                str ". If nothing happens, tap that link."
            ]
            script [] [
                    rawText ("""document.getElementById('go').href =
        '/index.html?__route=' + encodeURIComponent(location.pathname + location.search + location.hash)""")
            ]
        ]
    ]

let render() =
    page |> Giraffe.ViewEngine.RenderView.AsString.htmlDocument
