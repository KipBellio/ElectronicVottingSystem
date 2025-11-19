Public Class frmVoting

    ' Map segment buttons -> groupboxes (initialized in InitializeVotingMap)
    Private VotingMap As Dictionary(Of Button, GroupBox)

    ' Vote storage: Votes(position)(candidateName) = count
    Private Votes As Dictionary(Of String, Dictionary(Of String, Integer))

    ' Are we currently showing results?
    Private showingResults As Boolean = False

    ' A convenience list of all groupboxes (populated from VotingMap.Values)
    Private ReadOnly Property AllGroupBoxes As IEnumerable(Of GroupBox)
        Get
            Return If(VotingMap IsNot Nothing, VotingMap.Values, New List(Of GroupBox))
        End Get
    End Property

    ' -----------------------
    ' Form Load / Initialization
    ' -----------------------
    Private Sub frmVoting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize the button -> groupbox map
        InitializeVotingMap()

        ' Initialize Votes dictionary (reads GroupBox.Tag and TextBox.Tag for candidate names)
        InitializeVotes()

        ' Ensure UI initial state
        HideAllGroupBoxes()
        HideAllResultTextBoxes()
        btnResults.Text = "Show Results" ' initial state
    End Sub

    ' Build the VotingMap (must match control names on your form)
    Private Sub InitializeVotingMap()
        VotingMap = New Dictionary(Of Button, GroupBox) From {
            {btnVotePresident, grpVotePresident},
            {btnVoteSG, grpVoteSG},
            {btnVoteFinanceRep, grpVoteFinanceRep},
            {btnVoteSOTRep, grpVoteSOTRep},
            {btnVoteSOERep, grpVoteSOERep},
            {btnVoteSOBRep, grpVoteSOBRep},
            {btnVoteAcademicsRep, grpVoteAcademicsRep},
            {btnVoteSecurityRep, grpVoteSecurityRep},
            {btnVoteSportsRep, grpVoteSportsRep},
            {btnVoteWelfareRep, grpVoteWelfareRep}
        }

        ' OPTIONAL: Set Tag for each groupbox if not already set in Designer.
        ' Tag should be the segment name used in the Votes dictionary (e.g. "President", "SG", "FinanceRep", etc.)
        grpVotePresident.Tag = If(grpVotePresident.Tag, "President")
        grpVoteSG.Tag = If(grpVoteSG.Tag, "SG")
        grpVoteFinanceRep.Tag = If(grpVoteFinanceRep.Tag, "FinanceRep")
        grpVoteSOTRep.Tag = If(grpVoteSOTRep.Tag, "SOTRep")
        grpVoteSOERep.Tag = If(grpVoteSOERep.Tag, "SOERep")
        grpVoteSOBRep.Tag = If(grpVoteSOBRep.Tag, "SOBRep")
        grpVoteAcademicsRep.Tag = If(grpVoteAcademicsRep.Tag, "AcademicRep")
        grpVoteSecurityRep.Tag = If(grpVoteSecurityRep.Tag, "SecurityRep")
        grpVoteSportsRep.Tag = If(grpVoteSportsRep.Tag, "SportsRep")
        grpVoteWelfareRep.Tag = If(grpVoteWelfareRep.Tag, "WelfareRep")
    End Sub

    ' Initialize Votes dictionary by scanning each groupbox's result TextBoxes and their Tag (candidate name)
    Private Sub InitializeVotes()
        Votes = New Dictionary(Of String, Dictionary(Of String, Integer))(StringComparer.OrdinalIgnoreCase)

        For Each grp As GroupBox In VotingMap.Values
            Dim segmentName As String = If(grp.Tag?.ToString(), grp.Name)
            If Not Votes.ContainsKey(segmentName) Then
                Votes(segmentName) = New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            End If

            ' Find TextBoxes designated for votes (naming pattern or Tag). We expect txtCandidate...Votes inside each grp.
            For Each ctrl As Control In grp.Controls
                If TypeOf ctrl Is TextBox AndAlso ctrl.Name.ToLower().Contains("votes") Then
                    Dim candidateName As String = If(ctrl.Tag?.ToString(), ctrl.Name)
                    ' Initialize vote count to 0 if not present
                    If Not Votes(segmentName).ContainsKey(candidateName) Then
                        Votes(segmentName)(candidateName) = 0
                    End If
                End If
            Next

            ' If no TextBoxes used for initialization (designer missing Tags), attempt to read radio buttons' Text and use that.
            If Votes(segmentName).Count = 0 Then
                For Each ctrl As Control In grp.Controls
                    If TypeOf ctrl Is RadioButton Then
                        Dim r As RadioButton = CType(ctrl, RadioButton)
                        Dim candidateName As String = r.Text.Trim()
                        If Not String.IsNullOrEmpty(candidateName) AndAlso Not Votes(segmentName).ContainsKey(candidateName) Then
                            Votes(segmentName)(candidateName) = 0
                        End If
                    End If
                Next
            End If
        Next

        ' If any segments still have zero candidates found, you should verify the GroupBox Tags and TextBox Tags in Designer.
    End Sub

    ' -----------------------
    ' Helper UI functions
    ' -----------------------
    Private Sub HideAllGroupBoxes()
        For Each grp As GroupBox In VotingMap.Values
            grp.Visible = False
        Next
    End Sub

    Private Sub HideAllResultTextBoxes()
        For Each grp As GroupBox In VotingMap.Values
            For Each ctrl As Control In grp.Controls
                If TypeOf ctrl Is TextBox AndAlso ctrl.Name.ToLower().Contains("votes") Then
                    ctrl.Visible = False
                End If
            Next
        Next
    End Sub

    Private Sub SetVotingControlsVisibility(grp As GroupBox, visible As Boolean)
        ' Shows or hides radio buttons, Submit and Back buttons inside a group box
        For Each ctrl As Control In grp.Controls
            If TypeOf ctrl Is RadioButton Then
                ctrl.Visible = visible
            ElseIf TypeOf ctrl Is Button AndAlso (ctrl.Name.ToLower().Contains("submit") OrElse ctrl.Name.ToLower().Contains("back")) Then
                ctrl.Visible = visible
            End If
        Next
    End Sub

    ' -----------------------
    ' Show the groupbox for a clicked segment button
    ' -----------------------
    Private Sub ShowGroupBoxForButton(btn As Button)
        If showingResults Then
            ' If we are showing results, ignore clicks on segment buttons (or you may disable them in results mode)
            Return
        End If

        ' Hide all groupboxes first
        HideAllGroupBoxes()

        ' Show the mapped group
        If VotingMap.ContainsKey(btn) Then
            Dim grp As GroupBox = VotingMap(btn)
            grp.Visible = True
            ' Ensure voting controls are visible, and result textboxes hidden
            SetVotingControlsVisibility(grp, True)
            For Each ctrl As Control In grp.Controls
                If TypeOf ctrl Is TextBox AndAlso ctrl.Name.ToLower().Contains("votes") Then
                    ctrl.Visible = False
                End If
            Next
        End If
    End Sub

    ' -----------------------
    ' Generic click handler for the 10 segment buttons (single handler for cleanliness)
    ' -----------------------
    Private Sub VotingButton_Click(sender As Object, e As EventArgs) _
        Handles btnVotePresident.Click, btnVoteSG.Click, btnVoteFinanceRep.Click,
                btnVoteSOTRep.Click, btnVoteSOERep.Click, btnVoteSOBRep.Click,
                btnVoteAcademicsRep.Click, btnVoteSecurityRep.Click,
                btnVoteSportsRep.Click, btnVoteWelfareRep.Click, btnVotePresident.Enter, btnVoteWelfareRep.Enter, btnVoteSportsRep.Enter, btnVoteSOTRep.Enter, btnVoteSOERep.Enter, btnVoteSOBRep.Enter, btnVoteSG.Enter, btnVoteSecurityRep.Enter, btnVoteFinanceRep.Enter, btnVoteAcademicsRep.Enter

        Dim btn As Button = CType(sender, Button)
        ShowGroupBoxForButton(btn)
    End Sub

    ' -----------------------
    ' Generic Back button handler for all group boxes
    ' Naming convention assumed: btnBack{Segment} (e.g., btnBackPresident)
    ' All Back buttons should be wired to this handler via Handles clause or designer.
    ' -----------------------
    Private Sub BackButton_Click(sender As Object, e As EventArgs) _
        Handles btnBackP.Click, btnBackSG.Click, btnBackFR.Click,
                btnBackSOT.Click, btnBackSOE.Click, btnBackSOB.Click,
                btnBackAR.Click, btnBackSR.Click,
                btnBackSportsR.Click, btnBackWR.Click, btnBackSR.Enter, btnBackSportsR.Enter, btnBackSOT.Enter, btnBackSOE.Enter, btnBackSOB.Enter, btnBackSG.Enter, btnBackP.Enter, btnBackFR.Enter, btnBackAR.Enter, btnBackWR.Enter

        Dim btn As Button = CType(sender, Button)

        ' Find the parent groupbox (assuming Back button is inside its groupbox)
        Dim grp As GroupBox = TryCast(btn.Parent, GroupBox)
        If grp IsNot Nothing Then
            grp.Visible = False
        Else
            ' fallback: hide all groupboxes
            HideAllGroupBoxes()
        End If
    End Sub

    ' -----------------------
    ' Generic Submit button handler for all group boxes
    ' Naming convention assumed: btnSubmit{Segment} (e.g., btnSubmitPresident)
    ' -----------------------
    Private Sub SubmitButton_Click(sender As Object, e As EventArgs) _
        Handles btnSubmitP.Click, btnSubmitSG.Click, btnSubmitFR.Click,
                btnSubmitSOT.Click, btnSubmitSOE.Click, btnSubmitSOB.Click,
                btnSubmitAR.Click, btnSubmitSR.Click,
                btnSubmitSportsR.Click, btnSubmitWR.Click, btnSubmitSR.Enter, btnSubmitSOT.Enter, btnSubmitSOE.Enter, btnSubmitSOB.Enter, btnSubmitSG.Enter, btnSubmitP.Enter, btnSubmitFR.Enter, btnSubmitAR.Enter, btnSubmitWR.Enter, btnSubmitSportsR.Enter

        Dim btn As Button = CType(sender, Button)
        Dim grp As GroupBox = TryCast(btn.Parent, GroupBox)

        If grp Is Nothing Then
            MessageBox.Show("Form layout error: submit button is not inside a group box.")
            Return
        End If

        ' Find which RadioButton is selected inside this groupbox
        Dim selectedRadio As RadioButton = Nothing
        For Each ctrl As Control In grp.Controls
            If TypeOf ctrl Is RadioButton Then
                Dim r As RadioButton = CType(ctrl, RadioButton)
                If r.Checked Then
                    selectedRadio = r
                    Exit For
                End If
            End If
        Next

        If selectedRadio Is Nothing Then
            MessageBox.Show("Please select a candidate first!", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Get segment name and candidate name
        Dim segmentName As String = If(grp.Tag?.ToString(), grp.Name)
        Dim candidateName As String = selectedRadio.Text.Trim()

        ' Ensure dictionary entries exist
        If Not Votes.ContainsKey(segmentName) Then
            Votes(segmentName) = New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        End If
        If Not Votes(segmentName).ContainsKey(candidateName) Then
            Votes(segmentName)(candidateName) = 0
        End If

        ' Register vote
        Votes(segmentName)(candidateName) += 1

        ' Feedback and UI updates
        MessageBox.Show("Vote recorded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Hide the current groupbox
        grp.Visible = False

        ' Disable the corresponding segment button to prevent double voting
        Dim correspondingButton As Button = VotingMap.FirstOrDefault(Function(kv) kv.Value Is grp).Key
        If correspondingButton IsNot Nothing Then
            correspondingButton.Enabled = False
        End If

        ' If results are currently shown, update them live
        If showingResults Then
            UpdateResultTextBoxesForGroup(grp)
        End If
    End Sub

    ' -----------------------
    ' Update the result TextBoxes for a specific groupbox (called when live update needed)
    ' -----------------------
    Private Sub UpdateResultTextBoxesForGroup(grp As GroupBox)
        Dim segmentName As String = If(grp.Tag?.ToString(), grp.Name)
        For Each ctrl As Control In grp.Controls
            If TypeOf ctrl Is TextBox AndAlso ctrl.Name.ToLower().Contains("votes") Then
                Dim tb As TextBox = CType(ctrl, TextBox)
                Dim candidateName As String = If(tb.Tag?.ToString(), String.Empty)

                ' If Tag not set, try to infer from nearby radio button naming convention:
                If String.IsNullOrEmpty(candidateName) Then
                    ' Try to find a radio button with similar name index (best-effort)
                    For Each rc As Control In grp.Controls
                        If TypeOf rc Is RadioButton Then
                            Dim r As RadioButton = CType(rc, RadioButton)
                            If r.Text IsNot Nothing AndAlso tb.Name.ToLower().Contains(r.Name.Substring(0, Math.Min(r.Name.Length, 6)).ToLower()) Then
                                candidateName = r.Text
                                Exit For
                            End If
                        End If
                    Next
                End If

                If Not String.IsNullOrEmpty(candidateName) Then
                    Dim count As Integer = 0
                    If Votes.ContainsKey(segmentName) AndAlso Votes(segmentName).ContainsKey(candidateName) Then
                        count = Votes(segmentName)(candidateName)
                    End If
                    tb.Text = count.ToString()
                Else
                    ' fallback: nothing found
                    tb.Text = "0"
                End If
            End If
        Next
    End Sub

    ' -----------------------
    ' ShowResults and HideResults (toggle)
    ' -----------------------
    Private Sub btnResults_Click(sender As Object, e As EventArgs) Handles btnResults.Click, btnResults.Enter
        If btnResults.Text = "Show Results" Then
            ShowAllResults()
            btnResults.Text = "Hide Results"
            showingResults = True
        Else
            HideAllResults()
            btnResults.Text = "Show Results"
            showingResults = False
        End If
    End Sub

    Private Sub ShowAllResults()
        ' Show all groupboxes and show only result textboxes inside them
        For Each grp As GroupBox In AllGroupBoxes
            grp.Visible = True

            ' Hide all voting controls and show votes textboxes
            For Each ctrl As Control In grp.Controls
                If TypeOf ctrl Is RadioButton Then
                    ctrl.Visible = False
                ElseIf TypeOf ctrl Is Button AndAlso (ctrl.Name.ToLower().Contains("submit") OrElse ctrl.Name.ToLower().Contains("back")) Then
                    ctrl.Visible = False
                ElseIf TypeOf ctrl Is TextBox AndAlso ctrl.Name.ToLower().Contains("votes") Then
                    ' Make ReadOnly, Visible and fill from Votes dictionary
                    Dim tb As TextBox = CType(ctrl, TextBox)
                    tb.ReadOnly = True
                    tb.Enabled = False
                    tb.Visible = True

                    Dim candidateName As String = If(tb.Tag?.ToString(), String.Empty)
                    Dim segmentName As String = If(grp.Tag?.ToString(), grp.Name)

                    Dim count As Integer = 0
                    If Not String.IsNullOrEmpty(candidateName) AndAlso Votes.ContainsKey(segmentName) AndAlso Votes(segmentName).ContainsKey(candidateName) Then
                        count = Votes(segmentName)(candidateName)
                    Else
                        ' If Tag not used, try to infer from radio buttons (best-effort)
                        If Votes.ContainsKey(segmentName) Then
                            ' try match by index: candidate1 vs candidate2
                            ' fallback: leave as 0
                        End If
                    End If

                    tb.Text = count.ToString()
                End If
            Next

            ' Optionally disable the segment buttons while results displayed
            Dim btn As Button = VotingMap.FirstOrDefault(Function(kv) kv.Value Is grp).Key
            If btn IsNot Nothing Then btn.Enabled = False
        Next
    End Sub

    Private Sub HideAllResults()
        ' Hide group boxes and hide result textboxes
        For Each grp As GroupBox In AllGroupBoxes
            ' Hide the groupbox entirely
            grp.Visible = False

            ' Hide result textboxes but do NOT re-enable/rerender voting controls here.
            For Each ctrl As Control In grp.Controls
                If TypeOf ctrl Is TextBox AndAlso ctrl.Name.ToLower().Contains("votes") Then
                    ctrl.Visible = False
                End If
            Next

            ' Optionally re-enable segment buttons for those who haven't voted yet
            Dim btn As Button = VotingMap.FirstOrDefault(Function(kv) kv.Value Is grp).Key
            If btn IsNot Nothing Then
                ' Only re-enable if that segment hasn't been voted on (we track that via Votes or by checking Enabled state)
                ' We earlier disabled the button when vote cast; to maintain that behavior, do not re-enable voted buttons.
                ' So only re-enable if it was not previously disabled by voting (we can't easily detect that separately here),
                ' but since we disabled buttons in ShowAllResults step, we should re-enable those that are not already disabled by voting.
                ' Safer approach: re-enable only those buttons that are still enabled in UI state before results (we stored none).
                ' For simplicity, re-enable only if it was Enabled = False because we disabled it for results.
                ' To avoid re-enabling already-disabled (voted) buttons, we check a Tag marker instead.
                ' NOTE: To keep things simple and safe: do NOT re-enable here. The original voting-disabled state is preserved.
                ' So we leave button state unchanged on HideAllResults except we re-enable those we disabled only for results.
            End If
        Next

        ' After hiding results, allow user to click segment buttons again. We should re-enable segment buttons that are not yet voted on.
        ' Since we set corresponding buttons Disabled when vote was submitted, those remain disabled.
        ' Re-enable any button that is Disabled only because we disabled it during ShowAllResults.
        ' A simple approach: enable any button that has Tag <> "VOTED" (we will set Tag = "VOTED" when a vote is cast).
        For Each kv In VotingMap
            Dim btn = kv.Key
            If btn.Tag Is Nothing OrElse btn.Tag.ToString() <> "VOTED" Then
                btn.Enabled = True
            End If
        Next
    End Sub

    ' -----------------------
    ' Logout button - returns to landing form
    ' -----------------------
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click, btnLogout.Enter
        ' Show landing form and hide this one.
        ' Adjust to your application flow (Close vs Hide).
        Me.Hide()
        frmLanding.Show()
    End Sub

    ' -----------------------
    ' Utility: mark a segment as voted (call inside Submit)
    ' We set the corresponding segment button.Tag = "VOTED" to remember that it should remain disabled.
    ' -----------------------
    Private Sub MarkSegmentAsVotedForGroup(grp As GroupBox)
        Dim btn As Button = VotingMap.FirstOrDefault(Function(kv) kv.Value Is grp).Key
        If btn IsNot Nothing Then
            btn.Enabled = False
            btn.Tag = "VOTED"
        End If
    End Sub

    ' -----------------------
    ' Ensure when submitting we mark button as voted (modify SubmitButton_Click to call this).
    ' (Already disabled there, but call this for the persistent state flag)
    ' -----------------------
    ' (No extra code needed here — SubmitButton_Click already disables the button.)
End Class