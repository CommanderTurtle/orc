module LooseScrew.IndexHtml

open Giraffe.ViewEngine

let page =
    html [ _lang "en" ] [
        head [] [
            meta [ attr "charset" "UTF-8" ]
            meta [ attr "name" "viewport"; attr "content" "width=device-width, initial-scale=1.0" ]
            meta [ attr "name" "description"; attr "content" "Loose Screw LLC — handyman services in Brooksville, Florida. Repairs, mounting, assembly, painting, and odd jobs across Hernando, Pasco, and Citrus counties. Brick by brick, it's handled." ]
            meta [ attr "property" "og:type"; attr "content" "website" ]
            meta [ attr "property" "og:title"; attr "content" "Loose Screw LLC — Handyman Services | Brooksville, FL" ]
            meta [ attr "property" "og:description"; attr "content" "Registered, covered, on time. Fixed prices and photo-logged work across Hernando, Pasco & Citrus counties. Free quotes, same business day." ]
            meta [ attr "property" "og:image"; attr "content" "https://loosescrew.org/assets/og-BevxbSLd.webp" ]
            meta [ attr "name" "twitter:card"; attr "content" "summary_large_image" ]
            link [ attr "rel" "icon"; _type "image/svg+xml"; _href "data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCA2NCA2NCIgd2lkdGg9IjY0IiBoZWlnaHQ9IjY0IgogICAgIHJvbGU9ImltZyIgYXJpYS1sYWJlbGxlZGJ5PSJmc1RpdGxlIiBjbGFzcz0ibHMtZmF2aWNvbiI+CiAgPHRpdGxlIGlkPSJmc1RpdGxlIj5Mb29zZSBTY3JldyBIYW5keW1hbiBDby4g4oCUIGhvbWU8L3RpdGxlPgoKICA8ZGVmcz4KICAgIDxsaW5lYXJHcmFkaWVudCBpZD0iZnNUaWxlIiB4MT0iNiIgeTE9IjIiIHgyPSI1OCIgeTI9IjYyIiBncmFkaWVudFVuaXRzPSJ1c2VyU3BhY2VPblVzZSI+CiAgICAgIDxzdG9wIG9mZnNldD0iMCIgc3RvcC1jb2xvcj0iIzNCODJGNiIvPgogICAgICA8c3RvcCBvZmZzZXQ9Ii41NSIgc3RvcC1jb2xvcj0iIzFENEVEOCIvPgogICAgICA8c3RvcCBvZmZzZXQ9IjEiIHN0b3AtY29sb3I9IiMwQjI1NDUiLz4KICAgIDwvbGluZWFyR3JhZGllbnQ+CiAgICA8bGluZWFyR3JhZGllbnQgaWQ9ImZzU3RlZWwiIHgxPSIxOCIgeTE9IjgiIHgyPSI0MiIgeTI9IjU2IiBncmFkaWVudFVuaXRzPSJ1c2VyU3BhY2VPblVzZSI+CiAgICAgIDxzdG9wIG9mZnNldD0iMCIgc3RvcC1jb2xvcj0iI0ZGRkZGRiIvPgogICAgICA8c3RvcCBvZmZzZXQ9Ii41NSIgc3RvcC1jb2xvcj0iI0RERUJGRiIvPgogICAgICA8c3RvcCBvZmZzZXQ9IjEiIHN0b3AtY29sb3I9IiNBOUNCRjUiLz4KICAgIDwvbGluZWFyR3JhZGllbnQ+CiAgICA8Y2xpcFBhdGggaWQ9ImZzVGlsZUNsaXAiPjxyZWN0IHdpZHRoPSI2NCIgaGVpZ2h0PSI2NCIgcng9IjE1Ii8+PC9jbGlwUGF0aD4KICAgIDxjbGlwUGF0aCBpZD0iZnNTaGFmdCI+PHBhdGggZD0iTTIzIDI0aDE4TDMyIDU0eiIvPjwvY2xpcFBhdGg+CiAgPC9kZWZzPgoKICA8c3R5bGU+CiAgICAubHMtZmF2aWNvbntjdXJzb3I6cG9pbnRlcn0KICAgIC5mcy1zY3Jld3t0cmFuc2Zvcm0tb3JpZ2luOjMycHggMzFweDt0cmFuc2Zvcm06cm90YXRlKDApO3RyYW5zaXRpb246dHJhbnNmb3JtIC43NXMgY3ViaWMtYmV6aWVyKC4yLDEuNTUsLjM1LDEpfQogICAgLmZzLXRpbGV7dHJhbnNpdGlvbjpmaWx0ZXIgLjRzIGVhc2V9CiAgICAubHMtZmF2aWNvbjpob3ZlciAuZnMtc2NyZXcsLmxzLWZhdmljb246Zm9jdXMtdmlzaWJsZSAuZnMtc2NyZXd7dHJhbnNmb3JtOnJvdGF0ZSgtMTE4ZGVnKX0KICAgIC5scy1mYXZpY29uOmhvdmVyIC5mcy10aWxle2ZpbHRlcjpicmlnaHRuZXNzKDEuMTIpfQogICAgQG1lZGlhIChwcmVmZXJzLXJlZHVjZWQtbW90aW9uOnJlZHVjZSl7LmZzLXNjcmV3LC5mcy10aWxle3RyYW5zaXRpb246bm9uZX19CiAgPC9zdHlsZT4KCiAgPGcgY2xpcC1wYXRoPSJ1cmwoI2ZzVGlsZUNsaXApIj4KICAgIDxyZWN0IGNsYXNzPSJmcy10aWxlIiB3aWR0aD0iNjQiIGhlaWdodD0iNjQiIHJ4PSIxNSIgZmlsbD0idXJsKCNmc1RpbGUpIi8+CiAgICA8Y2lyY2xlIGN4PSIxMiIgY3k9IjYiIHI9IjM0IiBmaWxsPSIjZmZmIiBvcGFjaXR5PSIuMTAiLz4KICAgIDxnIGNsYXNzPSJmcy1zY3JldyI+CiAgICAgIDxwYXRoIGQ9Ik0yMyAyNGgxOEwzMiA1NHoiIGZpbGw9InVybCgjZnNTdGVlbCkiLz4KICAgICAgPGcgY2xpcC1wYXRoPSJ1cmwoI2ZzU2hhZnQpIiBmaWxsPSJub25lIiBzdHJva2U9IiMxMjM3NkUiIHN0cm9rZS1vcGFjaXR5PSIuNSIKICAgICAgICAgc3Ryb2tlLXdpZHRoPSIyLjYiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCI+CiAgICAgICAgPHBhdGggZD0iTTE3IDI3bDE1IDYgMTUtNiIvPgogICAgICAgIDxwYXRoIGQ9Ik0xOCAzNWwxNCA2IDE0LTYiLz4KICAgICAgICA8cGF0aCBkPSJNMjAgNDNsMTIgNSAxMi01Ii8+CiAgICAgIDwvZz4KICAgICAgPHBhdGggZD0iTTI2IDI1TDMyIDUxIiBmaWxsPSJub25lIiBzdHJva2U9IiNmZmYiIHN0cm9rZS1vcGFjaXR5PSIuNDUiCiAgICAgICAgICAgIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIGNsaXAtcGF0aD0idXJsKCNmc1NoYWZ0KSIvPgogICAgICA8cGF0aCBkPSJNMTggMTBoMjhsLTUgMTRIMjN6IiBmaWxsPSJ1cmwoI2ZzU3RlZWwpIiBzdHJva2U9InVybCgjZnNTdGVlbCkiCiAgICAgICAgICAgIHN0cm9rZS13aWR0aD0iNCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPgogICAgICA8cmVjdCB4PSIyMSIgeT0iMTEiIHdpZHRoPSIyMiIgaGVpZ2h0PSI2IiByeD0iMyIgZmlsbD0iIzBCMjU0NSIgb3BhY2l0eT0iLjc4Ii8+CiAgICA8L2c+CiAgPC9nPgo8L3N2Zz4K" ]
            title [] [
                str "Loose Screw LLC — Handyman Services | Brooksville, FL"
            ]
            script [ _type "module"; attr "crossorigin" ""; _src "/assets/index-D-Iy53Ii.js" ] [ rawText ("""""") ]
            link [ attr "rel" "stylesheet"; attr "crossorigin" ""; _href "/assets/index-CvtXXPlu.css" ]
        ]
        body [] [
            div [ _id "root" ] []
        ]
    ]

let render() =
    page |> Giraffe.ViewEngine.RenderView.AsString.htmlDocument
