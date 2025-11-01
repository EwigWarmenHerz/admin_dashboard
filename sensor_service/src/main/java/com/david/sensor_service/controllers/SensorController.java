package com.david.sensor_service.controllers;

import org.jspecify.annotations.NonNull;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import module java.base;

import static java.lang.IO.println;

@RestController
@RequestMapping("api/v1/sensors/gather")
public class TestController {
    @PostMapping
    public ResponseEntity<?> checkThread() {
        var thread = Thread.currentThread();
        return ResponseEntity.ok("ok");
    }
}
