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
	/// RenderSettingsChangeRequestHandlerEntityData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IRenderSettingsChangeRequestHandlerEntityData :
		ISportsRenderSettingsChangeRequestHandlerEntityData,
		IEntityData
	{
		/// <remarks>
		/// ForceTransparentDecalsOn: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool ForceTransparentDecalsOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
