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
	/// AntEffectDriverComponentData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IAntEffectDriverComponentData :
		IComponentData
	{
		/// <remarks>
		/// EffectTables: 'AntEffectTableData[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IAntEffectTableData?> EffectTables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
