package ddss.common.dto;

import lombok.Getter;
import lombok.Setter;

/** Wire payload for the free-space query between Catalog and Storage. */
@Getter
@Setter
public class AvailableMegabytesNumber {

    private long value;

    public AvailableMegabytesNumber() {
    }

    public AvailableMegabytesNumber(long value) {
        this.value = value;
    }
}
