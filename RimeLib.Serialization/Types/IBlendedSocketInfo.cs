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
	/// BlendedSocketInfo, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBlendedSocketInfo :
		IAppearanceSocketInfo
	{
		/// <remarks>
		/// Socket1: 'AppearanceSocketInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAppearanceSocketInfo? Socket1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Socket2: 'AppearanceSocketInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAppearanceSocketInfo? Socket2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendFactorGamestate: 'AntRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in DAI.<br/>
		/// </remarks>
		IAntRef BlendFactorGamestate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
