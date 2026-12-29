///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// SoldierLeaningBinding, declared in Casablanca, Havana, Kingston, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Kingston, ValueType in Havana, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISoldierLeaningBinding
	{
		/// <remarks>
		/// LeanSideways: 'AntRef' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef LeanSideways
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lean: 'AntRef' in Havana, Warsaw.<br/>
		/// Flags: Blittable in Havana, Warsaw.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana, Warsaw.<br/>
		/// </remarks>
		IAntRef Lean
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
