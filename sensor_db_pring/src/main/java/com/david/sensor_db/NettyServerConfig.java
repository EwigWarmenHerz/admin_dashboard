package com.david.sensor_db;

import org.jspecify.annotations.NonNull;
import org.springframework.boot.reactor.netty.NettyReactiveWebServerFactory;
import org.springframework.boot.web.server.WebServerFactoryCustomizer;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class NettyServerConfig {

    @Bean
    public WebServerFactoryCustomizer<@NonNull NettyReactiveWebServerFactory> nettyCustomizer() {
        return factory -> factory.addServerCustomizers(
            httpServer -> httpServer.httpRequestDecoder(
                decoder -> decoder
                    .maxInitialLineLength(8192)
                    .maxHeaderSize(16384)
                    .maxChunkSize(50 * 1024 * 1024) // 50MB chunks
            )
        );
    }
}