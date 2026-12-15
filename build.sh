#!/bin/bash
cd "$(dirname "$0")"
unset CustomAfterMicrosoftCommonCrossTargetingTargets CustomAfterMicrosoftCommonTargets
rm -rf hrmvc/bin hrmvc/obj && dotnet publish hrmvc -c Release -o /c/hrmvc/SourceCode && rm -rf hrmvc/bin hrmvc/obj
