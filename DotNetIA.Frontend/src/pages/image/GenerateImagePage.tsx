import { useState } from "react";

export default function GenerateImagePage() {
  const [prompt, setPrompt] = useState("");
  const [images, setImages] = useState<string[]>([]);
  const [status, setStatus] = useState<"idle" | "loading" | "error">("idle");
  const [errorMessage, setErrorMessage] = useState("");

  const askAi = async () => {
    if (!prompt) return;

    setStatus("loading");
    setErrorMessage("");

    const url = `http://localhost:8080/ai/generate-image?prompt=${encodeURIComponent(prompt)}`;

    try {
      const res = await fetch(url);
      if (!res.ok) throw new Error("Error fetching AI response.");

      const data = await res.json();
      setImages(Array.isArray(data) ? data : []);
      setStatus("idle");
    } catch (error) {
      console.error(error);
      setErrorMessage("Something went wrong. Please try again.");
      setStatus("error");
    }
  };

  return (
    <div className="max-w-3xl mx-auto p-6 flex flex-col gap-8">
      <header>
        <h2 className="text-3xl font-bold text-white mb-2">
          Generate an AI image
        </h2>
        <p className="text-slate-400">
          Use your creativity and make a request!
        </p>
      </header>

      <div className="flex flex-col md:flex-row items-center gap-2 p-1.5 bg-white/5 border border-white/10 rounded-xl focus-within:ring-2 focus-within:ring-white/20 focus-within:border-white/30 transition-all backdrop-blur-sm">
        <input
          type="text"
          value={prompt}
          onChange={(e) => setPrompt(e.target.value)}
          placeholder="A cyberpunk cat in neon Tokyo..."
          className="flex-1 bg-transparent border-none px-4 py-2.5 text-white placeholder:text-slate-500 focus:outline-none"
        />
        <button
          onClick={askAi}
          disabled={status === "loading"}
          className="bg-white text-slate-900 px-6 py-2.5 rounded-lg font-bold hover:bg-slate-200 transition-colors disabled:opacity-50 disabled:cursor-not-allowed whitespace-nowrap"
        >
          {status === "loading" ? "Generating..." : "Generate"}
        </button>
      </div>

      <div className="min-h-75 bg-white/5 border border-white/10 rounded-2xl p-6 backdrop-blur-md relative overflow-hidden">
        <span className="text-[10px] uppercase tracking-widest text-slate-500 font-bold mb-6 block border-b border-white/5 pb-2">
          Gallery Output
        </span>

        <div
          className="grid grid-cols-1 sm:grid-cols-none gap-4 justify-center items-center"
          style={{
            display: "grid",
            gridTemplateColumns:
              images.length > 1
                ? "repeat(auto-fit, minmax(300px, 1fr))"
                : "1fr",
          }}
        >
          {status === "loading" ? (
            <div className="aspect-square max-w-md w-full mx-auto bg-white/5 animate-pulse rounded-lg border border-white/10 flex flex-col items-center justify-center gap-3">
              <div className="w-8 h-8 border-2 border-white/20 border-t-white/80 rounded-full animate-spin" />
              <span className="text-slate-600 text-xs italic font-medium">
                Creating magic...
              </span>
            </div>
          ) : status === "error" ? (
            <div className="col-span-full py-10 text-center">
              <p className="text-red-400/80 bg-red-400/10 inline-block px-4 py-2 rounded-lg border border-red-400/20">
                {errorMessage}
              </p>
            </div>
          ) : images.length > 0 ? (
            images.map((base64String, index) => (
              <div
                key={index}
                className="group overflow-hidden rounded-xl shadow-2xl border border-white/10 max-w-md mx-auto w-full transition-all hover:border-white/30"
              >
                <img
                  src={base64String}
                  alt={`Generated ${index}`}
                  className="w-full h-auto object-cover"
                />
              </div>
            ))
          ) : (
            <div className="col-span-full flex flex-col items-center justify-center py-20 border-2 border-dashed border-white/5 rounded-xl">
              <div className="w-16 h-16 bg-white/5 rounded-full flex items-center justify-center mb-4 text-2xl animate-bounce">
                🖼️
              </div>
              <p className="text-slate-500 italic text-sm text-center">
                Your masterpiece will appear here.
                <br />
                <span className="text-slate-600">
                  Try describing something surreal!
                </span>
              </p>
            </div>
          )}
        </div>

        <div className="absolute -bottom-10 -right-10 w-40 h-40 bg-purple-500/10 blur-3xl rounded-full pointer-events-none" />
      </div>
    </div>
  );
}
