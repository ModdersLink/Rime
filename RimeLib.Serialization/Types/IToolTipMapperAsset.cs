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
	/// ToolTipMapperAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IToolTipMapperAsset :
		IAsset
	{
		/// <remarks>
		/// ToolTipSymbols: 'ToolTipEntry[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IToolTipEntry?> ToolTipSymbols
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
