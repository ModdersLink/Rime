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
	/// CinebotCurveData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface ICinebotCurveData :
		IDataContainer
	{
		/// <remarks>
		/// ReactionInput: 'CinebotReactionInput' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		CinebotReactionInput ReactionInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackBoardVarName: 'CString' in Contact, DAI.<br/>
		/// Flags: LayoutImmutable in Contact, DAI.<br/>
		/// Default: "" in Contact, DAI.<br/>
		/// </remarks>
		string BlackBoardVarName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputScale: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 1.0 in Contact, DAI.<br/>
		/// </remarks>
		float OutputScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputScale: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 1.0 in Contact, DAI.<br/>
		/// </remarks>
		float InputScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Conditions: 'CinebotConditionData[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<ICinebotConditionData?> Conditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionCurve: 'Vec3[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IVec3> ReactionCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirrorInput: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: true in Contact, DAI.<br/>
		/// </remarks>
		bool MirrorInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XOR_Conditions: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool XOR_Conditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
