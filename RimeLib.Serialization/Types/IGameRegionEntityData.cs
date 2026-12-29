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
	/// GameRegionEntityData, declared in Beyond, Incom, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison.<br/>
	/// </remarks>
	public interface IGameRegionEntityData :
		IEntityData
	{
		/// <remarks>
		/// Regions: 'CString[]' in Beyond, Incom, Morrison.<br/>
		/// Flags: none in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		IList<string> Regions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
