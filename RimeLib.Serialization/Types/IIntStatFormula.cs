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
	/// IntStatFormula, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IIntStatFormula :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of IntStatFormula.Base, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntStatOpLookup?: 'IntStatOpLookup' from Beyond.<br/>
		/// IFloatStatOpLookup?: 'FloatStatOpLookup' from Morrison.<br/>
		/// </remarks>
		public union BaseUnion(IIntStatOpLookup?, IFloatStatOpLookup?);

		/// <remarks>
		/// MultiplicativeTagBonuses: 'StatFormulaTagBonuses' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IStatFormulaTagBonuses? MultiplicativeTagBonuses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditiveTagBonuses: 'StatFormulaTagBonuses' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IStatFormulaTagBonuses? AdditiveTagBonuses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Base: 'IntStatOpLookup' in Beyond, 'FloatStatOpLookup' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		BaseUnion Base
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bonuses: 'FloatStatOpLookup[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IFloatStatOpLookup?> Bonuses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiplicativeBonuses: 'FloatStatOpLookup[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IFloatStatOpLookup?> MultiplicativeBonuses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampData: 'IntStatClampData' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, none in Morrison.<br/>
		/// </remarks>
		IIntStatClampData ClampData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
