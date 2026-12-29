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
	/// InGameCameraEditorChannelData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IInGameCameraEditorChannelData :
		IAsset
	{
		/// <remarks>
		/// Channel: 'ICEChannel' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Name: "", Key: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IICEChannel Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Elements: 'ICEElement[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IICEElement> Elements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
