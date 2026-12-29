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
	/// MirrorableControllerAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IMirrorableControllerAsset :
		IControllerAsset
	{
		/// <summary>
		/// The type of MirrorableControllerAsset.ControllerAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IControllerAsset?: 'ControllerAsset' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// Void: 'Void' from Madden25.<br/>
		/// </remarks>
		public union ControllerAssetUnion(IControllerAsset?, Void);

		/// <summary>
		/// The type of MirrorableControllerAsset.EnabledGameState, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison.<br/>
		/// Void: 'Void' from Madden25.<br/>
		/// </remarks>
		public union EnabledGameStateUnion(IAntAsset?, Void);

		/// <remarks>
		/// ControllerAsset: 'ControllerAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison, 'Void' in Madden25.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ControllerAssetUnion ControllerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledGameState: 'AntAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26, Morrison, 'Void' in Madden25.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		EnabledGameStateUnion EnabledGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhaseOffset: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float PhaseOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
