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
	/// BFPlayerFilterExtEntityData, declared in Casablanca, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBFPlayerFilterExtEntityData :
		IEntityData
	{
		/// <remarks>
		/// ConsumableStat: 'CString[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<string> ConsumableStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForwardToSpectators: 'Boolean' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool ForwardToSpectators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Licenses: 'CString[]' in Tunguska, Warsaw.<br/>
		/// Flags: none in Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<string> Licenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Awards: 'AwardData[]' in Tunguska, Warsaw.<br/>
		/// Flags: none in Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IAwardData?> Awards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Consumables: 'CString[]' in Warsaw.<br/>
		/// Flags: none in Warsaw.<br/>
		/// </remarks>
		IList<string> Consumables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
