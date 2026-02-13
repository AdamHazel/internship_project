import type Uppy from "@uppy/core";
import Dashboard from "@uppy/react/dashboard";

import "@uppy/core/css/style.min.css";
import "@uppy/dashboard/css/style.min.css";

type GameImageDashboardProps = {
  uppy: Uppy;
};

export default function GameImageDashboard({ uppy }: GameImageDashboardProps) {
  return (
    <Dashboard
      uppy={uppy}
      proudlyDisplayPoweredByUppy={false}
      hideUploadButton={true}
      height={200}
    />
  );
}
