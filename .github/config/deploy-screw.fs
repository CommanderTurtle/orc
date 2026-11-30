module Config.Workflows.DeployScrew

let render() =
    Config.Workflows.DeployCommon.render {
        WorkflowName = "Deploy Screw"
        SourceFolder = "ls"
        TargetRepo = "screw-pages"
        TargetBranch = "main"
        TokenName = "GH_PAGES_TOKEN"
        UseSharedStrings = false
    }
