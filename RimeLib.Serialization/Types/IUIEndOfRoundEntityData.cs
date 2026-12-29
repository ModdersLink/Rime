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
	/// UIEndOfRoundEntityData, declared in Casablanca, Havana, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIEndOfRoundEntityData :
		IEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// EorTime: 'Float32' in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: 10.0 in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float EorTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreEorTime: 'Float32' in Havana, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Venice, Warsaw.<br/>
		/// Default: 10.0 in Havana, Venice, Warsaw.<br/>
		/// </remarks>
		float PreEorTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumBestItems: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 3 in Havana.<br/>
		/// </remarks>
		int NumBestItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
