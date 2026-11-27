<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CourseCard.ascx.cs" Inherits="BullEdge.Controls.CourseCard" %>

<div class="course-card">
    <div class="course-card-image course-visual">
        <span class="course-visual-text"><%= CourseTitle.Length > 0 ? CourseTitle.Substring(0, 1) : "B" %></span>
    </div>
    <div class="course-card-body">
        <div class="course-card-badges">
            <span class="badge badge-green"><%= CourseLevel %></span>
        </div>
        <h3 class="course-card-title"><%= CourseTitle %></h3>
        <p class="course-card-description"><%= CourseDescription %></p>
        <div class="course-card-info">
            <span><%= CourseDuration %></span>
        </div>
        <div class="course-card-footer">
            <a href="<%= ViewUrl %>" class="btn btn-primary">View Course</a>
        </div>
    </div>
</div>
