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
	/// EntityLinkData, declared in Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
	/// </remarks>
	public interface IEntityLinkData :
		IDataContainer
	{
		/// <remarks>
		/// LinkName: 'CString' in Casablanca, Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: "SpatialEntity" in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		string LinkName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
