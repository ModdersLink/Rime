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
	/// BFUIInteractionPromptNodeData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIInteractionPromptNodeData
	{
		/// <remarks>
		/// PromptWorldTransform: 'LinearTransform' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform PromptWorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PromptOffset: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 PromptOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PromptTargetOverride: 'GameQueryResult' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { GQRInternal: { Count: 0, Id0: 1048575, Id1: 1048575, Id2: 1048575, Id3: 1048575, Id4: 1048575, Id5: 1048575, Id6: 1048575, Id7: 1048575, Id8: 1048575, Id9: 1048575, ID10: 1048575, ID11: 1048575, Id12: 1048575, Id13: 1048575, Id14: 1048575, Id15: 1048575, Id16: 1048575, Id17: 1048575, Id18: 1048575, Id19: 1048575, Id20: 1048575, Id21: 1048575, Id22: 1048575, Id23: 1048575, Id24: 1048575, Id25: 1048575, Id26: 1048575, Id27: 1048575, Id28: 1048575, Id29: 1048575, Id30: 1048575, Id31: 1048575, Id32: 1048575, Id33: 1048575, Id34: 1048575, Id35: 1048575, Id36: 1048575, Id37: 1048575, Id38: 1048575, Id39: 1048575, Id40: 1048575, Id41: 1048575, Id42: 1048575, Id43: 1048575, Id44: 1048575, Id45: 1048575, Id46: 1048575, Id47: 1048575, Id48: 1048575, Id49: 1048575, Id50: 1048575, Id51: 1048575, Id52: 1048575, Id53: 1048575, Id54: 1048575, Id55: 1048575, Id56: 1048575, Id57: 1048575, Id58: 1048575, Id59: 1048575, Id60: 1048575, Id61: 1048575, Id62: 1048575, Id63: 1048575 } } in Glacier, { GQRInternal: { Count: 0, Id0: -1, Id1: -1, Id2: -1, Id3: -1, Id4: -1, Id5: -1, Id6: -1, Id7: -1, Id8: -1, Id9: -1, ID10: -1, ID11: -1, Id12: -1, Id13: -1, Id14: -1, Id15: -1, Id16: -1, Id17: -1, Id18: -1, Id19: -1, Id20: -1, Id21: -1, Id22: -1, Id23: -1, Id24: -1, Id25: -1, Id26: -1, Id27: -1, Id28: -1, Id29: -1, Id30: -1, Id31: -1, Id32: -1, Id33: -1, Id34: -1, Id35: -1, Id36: -1, Id37: -1, Id38: -1, Id39: -1, Id40: -1, Id41: -1, Id42: -1, Id43: -1, Id44: -1, Id45: -1, Id46: -1, Id47: -1, Id48: -1, Id49: -1, Id50: -1, Id51: -1, Id52: -1, Id53: -1, Id54: -1, Id55: -1, Id56: -1, Id57: -1, Id58: -1, Id59: -1, Id60: -1, Id61: -1, Id62: -1, Id63: -1 } } in Kingston.<br/>
		/// </remarks>
		IGameQueryResult PromptTargetOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionType: 'BFUIInteractionType' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		BFUIInteractionType InteractionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Progress: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float Progress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractKey: 'InputConceptIdentifier' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1384368388 in Glacier, Kingston.<br/>
		/// </remarks>
		InputConceptIdentifier InteractKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsActive: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool IsActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldToInteract: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool HoldToInteract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
