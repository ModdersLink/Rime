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
	/// BT_DoVarModify, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IBT_DoVarModify :
		IBTTaskFunc
	{
		/// <remarks>
		/// Variable: 'EModifiable' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		EModifiable Variable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifier: 'EModifier' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 1 in NFS12.<br/>
		/// </remarks>
		EModifier Modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
