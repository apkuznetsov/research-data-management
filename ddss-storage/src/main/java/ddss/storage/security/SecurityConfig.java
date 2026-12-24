package ddss.storage.security;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.security.config.annotation.web.builders.HttpSecurity;
import org.springframework.security.config.annotation.web.configuration.EnableWebSecurity;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.security.authentication.dao.DaoAuthenticationProvider;
import org.springframework.security.web.SecurityFilterChain;

@Configuration
@EnableWebSecurity
public class SecurityConfig {

    private final CatalogUserService catalogUserService;

    public SecurityConfig(CatalogUserService catalogUserService) {
        this.catalogUserService = catalogUserService;
    }

    @Bean
    public BCryptPasswordEncoder bCryptPasswordEncoder() {
        return new BCryptPasswordEncoder();
    }

    @Bean
    public DaoAuthenticationProvider daoAuthenticationProvider() {
        DaoAuthenticationProvider provider = new DaoAuthenticationProvider();
        provider.setUserDetailsService(catalogUserService);
        provider.setPasswordEncoder(bCryptPasswordEncoder());
        return provider;
    }

    @Bean
    public SecurityFilterChain filterChain(HttpSecurity http) throws Exception {
        // CSRF is disabled by design: this service exposes an HTTP Basic API for
        // non-browser clients (the device CLI and Catalog-to-Storage calls), and it
        // renders no state-changing HTML forms. The /storage/admin/available-megabytes
        // path stays permitAll, but its controller enforces admin credentials itself.
        // Revisit all of this if a browser client is ever attached directly.
        http.csrf().disable().authorizeRequests()
                .antMatchers("/js/**", "/error**", "/storage/register",
                        "/storage/admin/available-megabytes").permitAll()
                .anyRequest().authenticated()
                .and()
                .httpBasic();

        http.headers().frameOptions().disable();
        return http.build();
    }
}
