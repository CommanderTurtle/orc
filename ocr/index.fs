module PPOCR.IndexHtml

open Giraffe.ViewEngine

let page =
    html [ _lang "en" ] [
        head [] [
            meta [ attr "charset" "utf-8" ]
            meta [ attr "name" "viewport"; attr "content" "width=device-width,initial-scale=1" ]
            title [] [
                str "OCR"
            ]
            link [ attr "rel" "icon"; _href "data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg'/%3E" ]
            link [ attr "rel" "stylesheet"; _href "./style.css" ]
        ]
        body [] [
            main [] [
                header [] [
                    div [] [
                        p [ _class "eyebrow" ] [
                            str "Local vision · CPU / WASM"
                        ]
                        h1 [] [
                            str "OCR"
                            span [] [
                                str "& perception"
                            ]
                        ]
                    ]
                    a [ _href "./README.md" ] [
                        str "API & deployment ↗"
                    ]
                ]
                section [ _class "toolbar" ] [
                    label [] [
                        str "Engine"
                        select [ _id "engine" ] [
                            option [ attr "value" "paddle" ] [
                                str "Paddle · text"
                            ]
                            option [ attr "value" "mirage" ] [
                                str "Mirage · perception"
                            ]
                        ]
                    ]
                    label [ _class "file" ] [
                        str "Choose image"
                        input [ _id "file"; _type "file"; attr "accept" "image/*" ]
                    ]
                    label [ _id "backend-field" ] [
                        str "Runtime"
                        select [ _id "backend" ] [
                            option [ attr "value" "wasm" ] [
                                str "CPU / WASM"
                            ]
                            option [ attr "value" "auto" ] [
                                str "WebGPU with CPU fallback"
                            ]
                            option [ attr "value" "webgpu" ] [
                                str "WebGPU only"
                            ]
                        ]
                    ]
                    button [ _id "run"; attr "disabled" "" ] [
                        str "Recognize"
                    ]
                    button [ _id "cancel"; attr "disabled" "" ] [
                        str "Cancel"
                    ]
                ]
                div [ _id "mirage-options"; attr "hidden" "" ] [
                    div [ _class "settings-row" ] [
                        label [] [
                            str "Task"
                            select [ _id "task" ] [
                                option [ attr "value" "describe" ] [
                                    str "Describe image"
                                ]
                                option [ attr "value" "extract" ] [
                                    str "Answer a structured form"
                                ]
                            ]
                        ]
                        label [] [
                            str "Language"
                            select [ _id "language" ] [
                                option [ attr "value" "en" ] [
                                    str "English"
                                ]
                                option [ attr "value" "de" ] [
                                    str "Deutsch"
                                ]
                                option [ attr "value" "fr" ] [
                                    str "Français"
                                ]
                                option [ attr "value" "es" ] [
                                    str "Español"
                                ]
                                option [ attr "value" "it" ] [
                                    str "Italiano"
                                ]
                                option [ attr "value" "nl" ] [
                                    str "Nederlands"
                                ]
                                option [ attr "value" "pl" ] [
                                    str "Polski"
                                ]
                            ]
                        ]
                        span [ _class "model-note" ] [
                            str "51M · 22 MB · on-device"
                        ]
                    ]
                    fieldset [ _id "sections" ] [
                        legend [] [
                            str "Include"
                        ]
                        label [] [
                            input [ _type "checkbox"; attr "value" "scene"; attr "checked" "" ]
                            str "Scene"
                        ]
                        label [] [
                            input [ _type "checkbox"; attr "value" "objects"; attr "checked" "" ]
                            str "Objects"
                        ]
                        label [] [
                            input [ _type "checkbox"; attr "value" "text"; attr "checked" "" ]
                            str "Text"
                        ]
                        label [] [
                            input [ _type "checkbox"; attr "value" "regions" ]
                            str "Regions"
                        ]
                        label [] [
                            input [ _type "checkbox"; attr "value" "relations"; attr "checked" "" ]
                            str "Relations"
                        ]
                        label [] [
                            input [ _type "checkbox"; attr "value" "events" ]
                            str "Events"
                        ]
                        label [] [
                            input [ _type "checkbox"; attr "value" "reasoning" ]
                            str "Reasoning"
                        ]
                    ]
                    div [ _id "form-field"; attr "hidden" "" ] [
                        div [ _class "settings-row" ] [
                            label [] [
                                str "Preset"
                                select [ _id "preset" ] [
                                    option [ attr "value" "sign" ] [
                                        str "Sign type"
                                    ]
                                    option [ attr "value" "scene" ] [
                                        str "Scene & count"
                                    ]
                                    option [ attr "value" "custom" ] [
                                        str "Custom form"
                                    ]
                                ]
                            ]
                            span [ _class "model-note" ] [
                                str "Choices, bounded counts, strings and box references"
                            ]
                        ]
                        p [ _id "form-hint" ] [
                            str "Give each answer a name and say what it can contain. Enter only the fields here; the app adds the"
                            code [] [
                                str "form"
                            ]
                            str "wrapper."
                        ]
                        tag "textarea" [ _id "schema"; attr "aria-label" "Structured form JSON"; attr "aria-describedby" "form-hint"; attr "spellcheck" "false" ] [
                            str "{\"sign\":{\"enum\":[\"stop\",\"yield\",\"speed limit\"]}}"
                        ]
                        details [ _id "form-guide" ] [
                            summary [] [
                                str "How to write a Mirage form"
                            ]
                            p [] [
                                str "Try a photo of a road sign. Choose"
                                strong [] [
                                    str "Sign type"
                                ]
                                str ", then"
                                strong [] [
                                    str "Analyze"
                                ]
                                str ". Under"
                                strong [] [
                                    str "Decisions"
                                ]
                                str ","
                                code [] [
                                    str "sign"
                                ]
                                str "is the name you supplied and its value is the model’s choice. Edit the JSON and analyze again to ask different questions about the same photo."
                            ]
                            pre [] [
                                code [] [
                                    str "{\r\n  \"sign\": { \"enum\": [\"stop\", \"yield\", \"speed limit\"] },\r\n  \"location\": { \"x-source\": \"bbox\", \"x-of\": \"sign\" },\r\n  \"cars\": { \"type\": \"integer\", \"minimum\": 0, \"maximum\": 8 },\r\n  \"sign_text\": { \"type\": \"string\" }\r\n}"
                                ]
                            ]
                            dl [] [
                                dt [] [
                                    str "Choice"
                                ]
                                dd [] [
                                    code [] [
                                        str "enum"
                                    ]
                                    str "lists the possible answers. Use distinct labels that can be told apart from the image."
                                ]
                                dt [] [
                                    str "Box"
                                ]
                                dd [] [
                                    code [] [
                                        str "x-of"
                                    ]
                                    str "names an earlier choice field. The box is"
                                    code [] [
                                        str "[left, top, right, bottom]"
                                    ]
                                    str "on a 0–1000 scale for each image axis, not pixels."
                                ]
                                dt [] [
                                    str "Count"
                                ]
                                dd [] [
                                    str "Set both integer bounds, inclusive. Here"
                                    code [] [
                                        str "cars"
                                    ]
                                    str "can return 0 through 8."
                                ]
                                dt [] [
                                    str "Text"
                                ]
                                dd [] [
                                    code [] [
                                        str "string"
                                    ]
                                    str "asks for a short answer. For all the visible writing and its boxes instead, use"
                                    strong [] [
                                        str "Describe image → Text"
                                    ]
                                    str "."
                                ]
                            ]
                            p [] [
                                str "In the"
                                strong [] [
                                    str "JSON"
                                ]
                                str "tab, read"
                                code [] [
                                    str "form.sign.value"
                                ]
                                str "for the answer and"
                                code [] [
                                    str "form.sign.probabilities"
                                ]
                                str "for the choice scores."
                                code [] [
                                    str "\"-\""
                                ]
                                str "is the abstention option; a"
                                code [] [
                                    str "null"
                                ]
                                str "choice means no label was selected. Scores are estimates, so check the image when choices are close."
                            ]
                            a [ _href "https://cactuscompute.com/blog/mirage#give-it-a-decision-to-make"; attr "target" "_blank"; attr "rel" "noopener noreferrer" ] [
                                str "Cactus’s worked stop-sign example ↗"
                            ]
                        ]
                    ]
                    details [ _id "advanced" ] [
                        summary [] [
                            str "Detection settings"
                        ]
                        div [ _class "settings-row" ] [
                            label [] [
                                str "Object confidence"
                                input [ _id "confidence"; _type "number"; attr "min" "0"; attr "max" "1"; attr "step" "0.05"; attr "value" "0.5"; attr "required" "" ]
                            ]
                            label [] [
                                str "Text confidence"
                                input [ _id "text-confidence"; _type "number"; attr "min" "0"; attr "max" "1"; attr "step" "0.05"; attr "value" "0.35"; attr "required" "" ]
                            ]
                            label [] [
                                str "Objects"
                                input [ _id "max-objects"; _type "number"; attr "min" "1"; attr "max" "200"; attr "value" "20"; attr "required" "" ]
                            ]
                            label [] [
                                str "Text lines"
                                input [ _id "max-lines"; _type "number"; attr "min" "1"; attr "max" "500"; attr "value" "40"; attr "required" "" ]
                            ]
                            label [] [
                                str "Tokens"
                                input [ _id "max-tokens"; _type "number"; attr "min" "16"; attr "max" "4096"; attr "value" "512"; attr "required" "" ]
                            ]
                            label [] [
                                str "Masks"
                                select [ _id "mask-format" ] [
                                    option [ attr "value" "polygons" ] [
                                        str "Polygons"
                                    ]
                                    option [ attr "value" "largest" ] [
                                        str "Largest"
                                    ]
                                    option [ attr "value" "merged" ] [
                                        str "Merged"
                                    ]
                                ]
                            ]
                            label [] [
                                input [ _id "nms"; _type "checkbox"; attr "checked" "" ]
                                str "Suppress duplicate boxes"
                            ]
                            label [] [
                                str "Keyword hints"
                                input [ _id "keywords"; _type "text"; attr "placeholder" "Names, signs, labels"; attr "maxlength" "2000" ]
                            ]
                        ]
                    ]
                ]
                p [ _id "status"; attr "role" "status" ] [
                    str "Choose, drop, or paste an image. Nothing is uploaded."
                ]
                div [ _class "panels" ] [
                    section [ _id "drop"; _class "source" ] [
                        div [ _class "heading" ] [
                            h2 [] [
                                str "Source"
                            ]
                            label [ _id "overlay-field"; attr "hidden" "" ] [
                                input [ _id "show-overlay"; _type "checkbox"; attr "checked" "" ]
                                str "Overlays"
                            ]
                        ]
                        div [ _class "image" ] [
                            div [ _id "image-stage"; attr "hidden" "" ] [
                                img [ _id "preview"; _alt "Selected image" ]
                                tag "svg" [ _id "overlay"; attr "viewBox" "0 0 1000 1000"; attr "preserveAspectRatio" "none"; attr "aria-label" "Detected regions" ] []
                            ]
                            p [ _id "placeholder" ] [
                                str "Drop an image here"
                                br []
                                span [] [
                                    str "or paste from your clipboard"
                                ]
                            ]
                        ]
                    ]
                    section [ _class "output" ] [
                        div [ _class "heading" ] [
                            h2 [ _id "output-title" ] [
                                str "Text"
                            ]
                            button [ _id "copy"; attr "disabled" "" ] [
                                str "Copy"
                            ]
                            button [ _id "save"; attr "disabled" "" ] [
                                str "JSON"
                            ]
                        ]
                        nav [ _id "result-tabs"; attr "aria-label" "Result views"; attr "hidden" "" ] [
                            button [ attr "data-view" "overview"; attr "aria-pressed" "true" ] [
                                str "Overview"
                            ]
                            button [ attr "data-view" "objects"; attr "aria-pressed" "false" ] [
                                str "Objects"
                            ]
                            button [ attr "data-view" "text"; attr "aria-pressed" "false" ] [
                                str "Text"
                            ]
                            button [ attr "data-view" "relations"; attr "aria-pressed" "false" ] [
                                str "Relations"
                            ]
                            button [ attr "data-view" "form"; attr "aria-pressed" "false" ] [
                                str "Decisions"
                            ]
                            button [ attr "data-view" "json"; attr "aria-pressed" "false" ] [
                                str "JSON"
                            ]
                        ]
                        div [ _id "insights"; attr "hidden" "" ] []
                        tag "textarea" [ _id "text"; attr "aria-label" "Recognized text"; attr "spellcheck" "false"; attr "placeholder" "Recognized text appears here" ] []
                    ]
                ]
                footer [] [
                    span [ _id "details" ] [
                        str "Only the selected engine loads, when you run it. Model memory is released after each run."
                    ]
                    span [] [
                        str "PP-OCRv6 ·"
                        a [ _href "https://cactuscompute.com/blog/mirage"; attr "target" "_blank"; attr "rel" "noopener noreferrer" ] [
                            str "Cactus Mirage"
                        ]
                    ]
                ]
            ]
            script [ _type "module"; _src "./demo.js" ] [ rawText ("""""") ]
        ]
    ]

let render() =
    page |> Giraffe.ViewEngine.RenderView.AsString.htmlDocument
