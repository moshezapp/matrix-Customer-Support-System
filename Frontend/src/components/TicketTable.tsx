import { useNavigate } from "react-router-dom";
import type { Ticket } from "../types/ticket";
import { DataGrid } from "@mui/x-data-grid";
import type { GridColDef } from "@mui/x-data-grid";
import { Chip, Box, Typography } from "@mui/material";

interface Props {
  tickets: Ticket[];
  loading: boolean;
}

const statusColors: Record<string, "info" | "warning" | "success" | "default"> = {
  New: "info",
  InProgress: "warning",
  Resolved: "success",
  Closed: "default",
};

export default function TicketTable({ tickets, loading }: Props) {
  const navigate = useNavigate();

  const columns: GridColDef[] = [
    {
      field: "id",
      headerName: "ID",
      width: 120,
      renderCell: (params) => (
        <Typography variant="body2" fontFamily="monospace" color="text.secondary">
          {params.value?.slice(0, 8)}...
        </Typography>
      ),
    },
    { field: "fullName", headerName: "Name", flex: 1, minWidth: 140 },
    {
      field: "status",
      headerName: "Status",
      width: 130,
      renderCell: (params) => (
        <Chip
          label={params.value}
          size="small"
          color={statusColors[params.value as string] ?? "default"}
          variant="filled"
        />
      ),
    },
    {
      field: "description",
      headerName: "Description",
      flex: 2,
      minWidth: 200,
      renderCell: (params) => (
        <Box sx={{ whiteSpace: "normal", wordBreak: "break-word", py: 1, lineHeight: 1.5 }}>
          {params.value}
        </Box>
      ),
    },
    {
      field: "summary",
      headerName: "AI Summary",
      flex: 1.5,
      minWidth: 160,
      renderCell: (params) => (
        <Typography variant="body2" fontStyle="italic" color="text.secondary">
          {params.value ?? "—"}
        </Typography>
      ),
    },
    {
      field: "createdAt",
      headerName: "Created",
      width: 130,
      valueFormatter: (value: string) => new Date(value).toLocaleDateString(),
    },
  ];

  if (!loading && tickets.length === 0) {
    return (
      <Box sx={{ textAlign: "center", py: 6, color: "text.secondary" }}>
        <Typography>No tickets found.</Typography>
      </Box>
    );
  }

  return (
    <Box sx={{ bgcolor: "white", borderRadius: 2, overflow: "hidden" }}>
      <DataGrid
        rows={tickets}
        columns={columns}
        loading={loading}
        pageSizeOptions={[10, 25, 50]}
        initialState={{ pagination: { paginationModel: { pageSize: 10 } } }}
        onRowClick={(params) => navigate(`/tickets/${params.id}`)}
        sx={{
          border: "none",
          "& .MuiDataGrid-row": { cursor: "pointer" },
          "& .MuiDataGrid-row:hover": { bgcolor: "primary.50" },
        }}
        getRowHeight={() => "auto"}
        disableRowSelectionOnClick
        autoHeight
      />
    </Box>
  );
}
