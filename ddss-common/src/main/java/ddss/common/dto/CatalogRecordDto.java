package ddss.common.dto;

import lombok.Getter;
import lombok.Setter;

import java.time.LocalDateTime;

/** Wire view of a Catalog record (schema + description) exchanged with Device. */
@Getter
@Setter
public class CatalogRecordDto {

    private Integer id;
    private String about;
    private String protoScheme;
    private LocalDateTime createdAt;

    public CatalogRecordDto() {
    }

    public CatalogRecordDto(String about, String protoScheme) {
        this.about = about;
        this.protoScheme = protoScheme;
    }

    public CatalogRecordDto(String about, String protoScheme, LocalDateTime createdAt) {
        this(about, protoScheme);
        this.createdAt = createdAt;
    }

    public CatalogRecordDto(String about, String protoScheme, String createdAt) {
        this(about, protoScheme);
        this.createdAt = LocalDateTime.parse(createdAt);
    }

    public CatalogRecordDto(int id, String about, String protoScheme, LocalDateTime createdAt) {
        this(about, protoScheme, createdAt);
        this.id = id;
    }

    public CatalogRecordDto(int id, String about, String protoScheme, String createdAt) {
        this(about, protoScheme, createdAt);
        this.id = id;
    }
}
