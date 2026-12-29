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
	/// MultiPointLine, declared in Havana, NFS12, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana, NFS12, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IMultiPointLine
	{
		/// <remarks>
		/// Points: 'MultiPointLinePoint[]' in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<IMultiPointLinePoint> Points
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
