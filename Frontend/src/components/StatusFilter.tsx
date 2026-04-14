import { TicketStatus } from "../types/ticket";
import { FormControl, InputLabel, Select, MenuItem } from "@mui/material";

interface Props {
  value: TicketStatus | "";
  onChange: (status: TicketStatus | "") => void;
}

export default function StatusFilter({ value, onChange }: Props) {
  return (
    <FormControl size="small" sx={{ minWidth: 180 }}>
      <InputLabel>Status</InputLabel>
      <Select
        value={value}
        label="Status"
        onChange={(e) => onChange(e.target.value as TicketStatus | "")}
      >
        <MenuItem value="">All Statuses</MenuItem>
        {Object.values(TicketStatus).map((s) => (
          <MenuItem key={s} value={s}>{s}</MenuItem>
        ))}
      </Select>
    </FormControl>
  );
}
