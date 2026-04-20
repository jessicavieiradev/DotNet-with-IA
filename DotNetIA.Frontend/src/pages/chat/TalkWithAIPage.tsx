import { useState } from "react";

export default function TalkWithAIPage() {
  const [prompt, setPrompt] = useState("");
  const [chatResponse, setChatResponse] = useState("");

  const askAi = async () => {
    setChatResponse("Thinking...");
    const url =
      "http://localhost:8080/ai/ask-ai?prompt=" + encodeURIComponent(prompt);
    try {
      const res = await fetch(url);

      if (!res.ok) {
        throw new Error("Error fetching AI response.");
      }

      const data = await res.text();

      setChatResponse(data);
    } catch (error) {
      console.error("Error fetching AI response:", error);
      setChatResponse("Something went wrong. Please try again.");
    }
  };

  return (
    <div className="max-w-3xl mx-auto p-6 flex flex-col gap-6">
      <header>
        <h2 className="text-3xl font-bold text-white mb-2">Talk with AI</h2>
        <p className="text-slate-400">
          Get your questions answered!
        </p>
      </header>

      <div className="flex flex-col gap-4">
        <div className="relative group">
          <input
            type="text"
            value={prompt}
            onChange={(e) => setPrompt(e.target.value)}
            placeholder="Enter a prompt for AI..."
            className="w-full bg-white/5 border border-white/10 rounded-xl px-5 py-4 text-white 
                       placeholder:text-slate-500 focus:outline-none focus:ring-2 
                       focus:ring-white/20 focus:border-white/30 transition-all
                       backdrop-blur-sm"
          />
          <button
            onClick={askAi}
            className="absolute right-3 top-2.5 bg-white text-slate-900 px-4 py-1.5 
                       rounded-lg font-semibold hover:bg-slate-200 transition-colors cursor-pointer"
          >
            Ask AI
          </button>
        </div>

        <div
          className="min-h-50 bg-white/5 border border-white/10 rounded-2xl p-6 
                        backdrop-blur-md shadow-inner relative overflow-hidden"
        >
          <span className="text-[10px] uppercase tracking-widest text-slate-500 font-bold mb-4 block">
            AI Response
          </span>

          <div className="text-slate-200 leading-relaxed">
            {chatResponse ? (
              <p>{chatResponse}</p>
            ) : (
              <p className="text-slate-500 italic text-sm">
                Waiting your command...
              </p>
            )}
          </div>

          <div className="absolute -bottom-10 -right-10 w-32 h-32 bg-white/5 blur-3xl rounded-full pointer-events-none" />
        </div>
      </div>
    </div>
  );
}
