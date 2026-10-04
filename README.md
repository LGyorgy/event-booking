# Event Booking Platform

## Problem

This is an event booking platform where organisations can run events with limited capacity and attendees can book seats.

## Roles

- Owner: belongs to an organisation, responsible for creating and managing the events
- Staff: belongs to an organisation, assists the owner with managing the events
- Attendee: person who can book seats to attend events

## Challenges

- protection against overbooking with concurrent booking requests, to prevent lost or overlapping bookings and selling more seats than the available capacity when several people book the last place at the same time
- safe client retries of booking requests, to prevent accidental multiple bookings
- exactly one confirmation email per booking

## Open questions

- max tickets per booking
- cancellation rules
- role responsibilities and available actions
- waiting list rules

## Planned stack

ASP.NET Core Minimal APIs, Postgres, React, RabbitMQ
